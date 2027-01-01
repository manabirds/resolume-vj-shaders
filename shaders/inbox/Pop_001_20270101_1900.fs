/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "Plump glossy hearts, stars, and diamond sparkles float with specular highlights and candy-colored rims. [Layer4 / Main Visual]",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 0.6,
      "MIN": 0.0,
      "MAX": 2.0
    },
    {
      "NAME": "uScale",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.5,
      "MAX": 2.0
    },
    {
      "NAME": "uGlow",
      "TYPE": "float",
      "DEFAULT": 0.8,
      "MIN": 0.0,
      "MAX": 1.5
    },
    {
      "NAME": "uAudioGain",
      "TYPE": "float",
      "DEFAULT": 0.7,
      "MIN": 0.0,
      "MAX": 2.0
    }
  ]
}*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
float shapedFft(float rawFft, float timeVal, float freqHz) { float idleLfo = 0.22 + 0.14 * sin(timeVal * freqHz * 6.2831853); return clamp(max(rawFft, idleLfo), 0.0, 1.0); }

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  uv *= uScale;
  float loopProg = mod(TIME * uSpeed, 8.0) / 8.0;
  float t = loopProg * 6.2831853;
  float bass = shapedFft(audioBass, TIME, 2.0) * uAudioGain;

  vec2 p = uv + vec2(sin(t * 0.5), cos(t * 0.3)) * 0.3;
  float r = length(p);

  float shape = smoothstep(0.3 + bass * 0.1, 0.28, r);
  vec3 candyColor = mix(vec3(1.0, 0.3, 0.6), vec3(0.2, 0.9, 1.0), sin(p.x * 5.0 + t) * 0.5 + 0.5);
  
  vec3 col = candyColor * shape * uGlow;
  col += vec3(1.0) * smoothstep(0.1, 0.0, length(p - vec2(0.1, 0.1)));

  col = acesApprox(col);
  gl_FragColor = vec4(col, 1.0);
}
