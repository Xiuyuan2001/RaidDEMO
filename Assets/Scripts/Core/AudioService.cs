using System.Collections.Generic;
using UnityEngine;

namespace Game.Core
{
    /// <summary>
    /// 音频播放服务，统一管理 BGM 与对象池化 SFX 音源。
    /// </summary>
    public sealed class AudioService
    {
        private readonly ResourceService _resourceService;
        private readonly List<AudioSource> _sfxSources = new List<AudioSource>();
        private GameObject _root;
        private AudioSource _bgmSource;
        private float _masterVolume = 1f;
        private float _bgmVolume = 1f;
        private float _sfxVolume = 1f;

        public AudioService(ResourceService resourceService)
        {
            _resourceService = resourceService;
        }

        private void EnsureInitialized()
        {
            if (_root != null)
            {
                return;
            }

            _root = new GameObject("[AudioService]");
            if (Application.isPlaying)
            {
                UnityEngine.Object.DontDestroyOnLoad(_root);
            }

            _bgmSource = _root.AddComponent<AudioSource>();
            _bgmSource.loop = true;
            _bgmSource.playOnAwake = false;
        }

        public void PlayBgm(string assetPath, float volume = 1f, bool loop = true)
        {
            EnsureInitialized();
            AudioClip clip = _resourceService != null ? _resourceService.LoadAsset(assetPath) as AudioClip : null;
            if (clip == null)
            {
                Debug.LogWarning($"[AudioService] 未找到 BGM 音频资源: {assetPath}");
                return;
            }

            _bgmSource.clip = clip;
            _bgmSource.loop = loop;
            _bgmSource.volume = Mathf.Clamp01(volume) * _bgmVolume * _masterVolume;
            _bgmSource.Play();
        }

        public void StopBgm()
        {
            if (_bgmSource != null)
            {
                _bgmSource.Stop();
            }
        }

        public void PlaySfx(string assetPath, float volume = 1f)
        {
            EnsureInitialized();
            AudioClip clip = _resourceService != null ? _resourceService.LoadAsset(assetPath) as AudioClip : null;
            if (clip == null)
            {
                Debug.LogWarning($"[AudioService] 未找到 SFX 音频资源: {assetPath}");
                return;
            }

            AudioSource source = GetAvailableSfxSource();
            source.spatialBlend = 0f;
            source.volume = Mathf.Clamp01(volume) * _sfxVolume * _masterVolume;
            source.PlayOneShot(clip);
        }

        public void PlaySfxAtPoint(string assetPath, Vector3 position, float volume = 1f)
        {
            AudioClip clip = _resourceService != null ? _resourceService.LoadAsset(assetPath) as AudioClip : null;
            if (clip == null)
            {
                Debug.LogWarning($"[AudioService] 未找到空间音效资源: {assetPath}");
                return;
            }

            AudioSource.PlayClipAtPoint(clip, position, Mathf.Clamp01(volume) * _sfxVolume * _masterVolume);
        }

        public void SetMasterVolume(float volume)
        {
            _masterVolume = Mathf.Clamp01(volume);
            if (_bgmSource != null)
            {
                _bgmSource.volume = _bgmVolume * _masterVolume;
            }
        }

        public void SetBgmVolume(float volume)
        {
            _bgmVolume = Mathf.Clamp01(volume);
            if (_bgmSource != null)
            {
                _bgmSource.volume = _bgmVolume * _masterVolume;
            }
        }

        public void SetSfxVolume(float volume)
        {
            _sfxVolume = Mathf.Clamp01(volume);
        }

        public void Dispose()
        {
            _sfxSources.Clear();
            if (_root != null)
            {
                if (Application.isPlaying)
                {
                    UnityEngine.Object.Destroy(_root);
                }
                else
                {
                    UnityEngine.Object.DestroyImmediate(_root);
                }

                _root = null;
                _bgmSource = null;
            }
        }

        private AudioSource GetAvailableSfxSource()
        {
            for (int i = 0; i < _sfxSources.Count; i++)
            {
                if (_sfxSources[i] != null && !_sfxSources[i].isPlaying)
                {
                    return _sfxSources[i];
                }
            }

            AudioSource created = _root.AddComponent<AudioSource>();
            created.playOnAwake = false;
            _sfxSources.Add(created);
            return created;
        }
    }
}
