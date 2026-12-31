/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Stage laser beams fire from symmetrical corner and side emitters, creating brilliant additive intersection hot-spots in a crisscrossing web.",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.0,
      "MAX": 3.0
    },
    {
      "NAME": "uScale",
      "TYPE": "float",
      "DEFAULT": 2.0,
      "MIN": 0.5,
      "MAX": 5.0
    },
    {
      "NAME": "uGlow",
      "TYPE": "float",
      "DEFAULT": 1.2,
      "MIN": 0.2,
      "MAX": 2.5
    },
    {
      "NAME": "uSweepAmp",
      "TYPE": "float",
      "DEFAULT": 0.5,
      "MIN": 0.1,
      "MAX": 1.5
    },
    {
      "NAME": "uBeamWidth",
      "TYPE": "float",
      "DEFAULT": 0.01,
      "MIN": 0.002,
      "MAX": 0.04
    },
    {
      "NAME": "uEmitterSpread",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.5,
      "MAX": 2.0
    },
    {
      "NAME": "uAudioLow",
      "TYPE": "float",
      "DEFAULT": 0.0,
      "MIN": 0.0,
      "MAX": 1.0
    },
    {
      "NAME": "uAudioMid",
      "TYPE": "float",
      "DEFAULT": 0.0,
      "MIN": 0.0,
      "MAX": 1.0
    },
    {
      "NAME": "uAudioHigh",
      "TYPE": "float",
      "DEFAULT": 0.0,
      "MIN": 0.0,
      "MAX": 1.0
    },
    {
      "NAME": "uAlphaMode",
      "TYPE": "bool",
      "DEFAULT": true
    }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  vec2 p = vec2(abs(uv.x), uv.y);
  float t = mod(TIME * uSpeed, 8.0) * (6.2831853 / 8.0);
  float kick = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
  
  vec3 col = vec3(0.0);
  for (int i = 0; i < 6; i++) {
    float fi = float(i);
    float angle = (fi * 0.5235987 + t * 0.2) * uEmitterSpread;
    vec2 dir = vec2(cos(angle), sin(angle));
    
    float d = abs(dot(p, vec2(-dir.y, dir.x)) + sin(t + fi) * uSweepAmp);
    float beam = uBeamWidth / (d + 0.001);
    
    vec3 laserCol = mix(vec3(0.0, 0.9, 1.0), vec3(1.0, 0.1, 0.7), fract(fi * 0.25));
    col += laserCol * beam * uGlow * (1.0 + kick * 0.5);
  }
  
  col = col / (1.0 + col);
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
