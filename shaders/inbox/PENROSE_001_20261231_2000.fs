/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "An obsidian glass penrose quasicrystal vault shimmers with glowing golden-ratio ridges and sharp aperiodic rhombic tessellations.",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 0.3,
      "MIN": 0.0,
      "MAX": 2.0
    },
    {
      "NAME": "uScale",
      "TYPE": "float",
      "DEFAULT": 6.5,
      "MIN": 3.0,
      "MAX": 14.0
    },
    {
      "NAME": "uGlow",
      "TYPE": "float",
      "DEFAULT": 0.85,
      "MIN": 0.0,
      "MAX": 1.5
    },
    {
      "NAME": "uGoldMix",
      "TYPE": "float",
      "DEFAULT": 0.55,
      "MIN": 0.0,
      "MAX": 1.0
    },
    {
      "NAME": "uAudioGain",
      "TYPE": "float",
      "DEFAULT": 0.65,
      "MIN": 0.0,
      "MAX": 2.0
    }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  uv *= uScale;
  float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
  
  float s = 0.0;
  float ridgeMin = 10.0;
  for (int i = 0; i < 5; i++) {
    float ang = float(i) * 1.25663706 + 0.08 * sin(t * 0.25);
    float w = cos(dot(uv, vec2(cos(ang), sin(ang))) * 3.14159265 + t * 0.6);
    s += w;
    ridgeMin = min(ridgeMin, abs(w));
  }
  
  float edge = smoothstep(0.15, 0.0, ridgeMin);
  vec3 obsidian = vec3(0.02, 0.03, 0.06);
  vec3 gold = vec3(0.96, 0.77, 0.41);
  vec3 cyan = vec3(0.02, 0.71, 0.83);
  
  vec3 col = mix(obsidian, mix(cyan, gold, uGoldMix), edge * uGlow);
  col = col / (col + vec3(1.0));
  gl_FragColor = vec4(col, 1.0);
}
