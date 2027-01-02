/*{
  "CREDIT": "VJ.Manabirds / Kiwami VJ-Deck",
  "DESCRIPTION": "LIQUIDCHROME_001: Liquid Mercury Ripple Field with multi-source interfering wave heightmap, analytic 2.5D surface normals, crisp studio specular reflections, cool silver/gunmetal palette with subtle cyan edge tint, resolution-independent AA, micro-dither, and separated Bass/High audio response.",
  "ISFVSN": "2.0",
  "CATEGORIES": ["LIQUIDCHROME", "ABSTRACT", "CHROME", "LAYER4"],
  "INPUTS": [
    { "NAME": "uSpeed", "LABEL": "Wave Speed", "TYPE": "float", "DEFAULT": 1.05, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "uWaveFreq", "LABEL": "Ripple Density", "TYPE": "float", "DEFAULT": 12.0, "MIN": 5.0, "MAX": 22.0 },
    { "NAME": "uGlowGain", "LABEL": "Chrome Gain", "TYPE": "float", "DEFAULT": 1.26, "MIN": 0.3, "MAX": 2.5 },
    { "NAME": "uAudioBass", "LABEL": "Audio Bass", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "LABEL": "Audio High", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/

const float PI = 3.14159265359;

float hash21(vec2 p) {
  p = fract(p * vec2(127.1, 311.7));
  p += dot(p, p + 34.53);
  return fract(p.x * p.y);
}

float heightField(vec2 p, float t, float freq, float bass) {
  vec2 c1 = vec2(cos(t * 0.6) * 0.35, sin(t * 0.5) * 0.25);
  vec2 c2 = vec2(-cos(t * 0.45) * 0.38, sin(t * 0.72) * 0.22);
  float d1 = max(length(p - c1), 0.001);
  float d2 = max(length(p - c2), 0.001);
  float d3 = max(length(p), 0.001);
  float w = sin(d1 * freq - t * 3.0) * exp(-d1 * 1.1)
          + sin(d2 * (freq * 1.15) - t * 2.6) * exp(-d2 * 1.1)
          + sin(d3 * (freq * 0.85) - t * 3.4) * (0.45 + bass * 0.55) * exp(-d3 * 0.9);
  return w * 0.14;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
  float px = 1.5 / RENDERSIZE.y;
  float t = TIME * uSpeed;

  vec2 p = uv * (1.0 - uAudioBass * 0.12);
  float e = max(px * 1.5, 0.004);
  float hC = heightField(p, t, uWaveFreq, uAudioBass);
  float hX = heightField(p + vec2(e, 0.0), t, uWaveFreq, uAudioBass);
  float hY = heightField(p + vec2(0.0, e), t, uWaveFreq, uAudioBass);

  vec3 n = normalize(vec3((hC - hX) / e, (hC - hY) / e, 1.0));
  vec3 vDir = vec3(0.0, 0.0, 1.0);
  vec3 rDir = reflect(-vDir, n);

  // Studio softbox reflection strips on liquid mercury
  float strip1 = smoothstep(0.25, 0.88, sin(rDir.x * 5.0 + rDir.y * 2.0 + t * 0.3));
  float strip2 = pow(max(dot(n, normalize(vec3(0.55, 0.65, 0.52))), 0.0), 42.0);
  float fresnel = pow(1.0 - max(dot(n, vDir), 0.0), 2.4);

  vec3 silver = vec3(1.36, 1.42, 1.50);
  vec3 gunmetal = vec3(0.04, 0.05, 0.07);
  vec3 cyanTint = vec3(0.18, 0.98, 1.48);
  float hiBoost = 1.0 + uAudioHigh * 0.80;

  vec3 col = mix(gunmetal, silver * 0.82, strip1 * (0.45 + 0.55 * fresnel));
  col += cyanTint * fresnel * 0.85 * hiBoost;
  col += vec3(1.58, 1.62, 1.68) * strip2 * 1.45 * hiBoost;

  col *= uGlowGain;

  col = 1.0 - exp(-col * 1.28);
  float dither = (hash21(gl_FragCoord.xy + fract(TIME)) - 0.5) * (1.0 / 255.0);
  col = clamp(col + dither, 0.0, 1.0);

  gl_FragColor = vec4(col, 1.0);
}
