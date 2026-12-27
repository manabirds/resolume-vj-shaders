/*{
  "ISFVSN": "2.0",
  "TYPE": "FESTIVAL_SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Gossamer floating optical ribbons glide delicately across a pitch-black void, shimmering seamlessly across iridescent wavelengths determined by exact three-channel thin-film path-difference interference.",
  "INPUTS": [
    {
      "NAME": "speed",
      "TYPE": "float",
      "DEFAULT": 0.35,
      "MIN": 0.0,
      "MAX": 2.0
    },
    {
      "NAME": "uFilmThickness",
      "TYPE": "float",
      "DEFAULT": 1.2,
      "MIN": 0.4,
      "MAX": 3.0
    },
    {
      "NAME": "uGlow",
      "TYPE": "float",
      "DEFAULT": 0.85,
      "MIN": 0.0,
      "MAX": 1.5
    },
    {
      "NAME": "uAudioGain",
      "TYPE": "float",
      "DEFAULT": 0.65,
      "MIN": 0.0,
      "MAX": 2.0
    },
    {
      "NAME": "uAudioHigh",
      "TYPE": "float",
      "DEFAULT": 0.0,
      "MIN": 0.0,
      "MAX": 1.0
    },
    {
      "NAME": "hueShift",
      "TYPE": "float",
      "DEFAULT": 0.0,
      "MIN": 0.0,
      "MAX": 1.0
    }
  ]
}*/
#ifdef GL_ES
precision mediump float;
#endif

vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
float layer3Alpha(vec3 col, float floorLow, float floorHigh) { float lum = dot(col, vec3(0.2126, 0.7152, 0.0722)); return smoothstep(floorLow, floorHigh, lum); }
vec3 thinFilmSpectrum(float pathDiff) { return 0.5 + 0.5 * cos(6.2831853 * (pathDiff * vec3(1.0, 1.18, 1.42) + vec3(0.0, 0.15, 0.32))); }

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopProgress = mod(TIME * speed * 0.125, 1.0);
  float t = loopProgress * 6.2831853;
  
  float high = pow(clamp(uAudioHigh, 0.0, 1.0), 2.5);
  float ribbonCurve = sin(uv.x * 3.0 + t) * 0.3 + cos(uv.x * 1.5 - t * 0.5) * 0.2;
  float dist = abs(uv.y - ribbonCurve);
  
  float ribbonShape = smoothstep(0.15, 0.0, dist);
  float pathDiff = uFilmThickness * (1.0 + dist * 4.0 + high * 0.2 * sin(uv.x * 20.0 + t * 4.0));
  vec3 spectrum = thinFilmSpectrum(pathDiff);
  
  vec3 col = spectrum * ribbonShape * uGlow * 1.8;
  col = acesApprox(col);
  
  float edgeFade = smoothstep(0.85, 0.6, abs(uv.x));
  col *= edgeFade;
  
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
