/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Razor-thin laser beams fire symmetrically from four corner and side emitter hardpoints to slash pitch-black air, igniting blinding quadratic hotspots wherever opposing paths intersect.",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 0.8,
      "MIN": 0.0,
      "MAX": 3.0
    },
    {
      "NAME": "uScale",
      "TYPE": "float",
      "DEFAULT": 1.5,
      "MIN": 0.5,
      "MAX": 3.0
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
      "MAX": 0.03
    },
    {
      "NAME": "uEmitterSpread",
      "TYPE": "float",
      "DEFAULT": 0.8,
      "MIN": 0.2,
      "MAX": 1.5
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
  uv *= uScale;
  float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
  
  vec3 col = vec3(0.0);
  float audioBoost = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
  
  for (int i = 0; i < 6; i++) {
    float fi = float(i);
    float angle = t + fi * 1.04719755;
    vec2 p1 = vec2(sin(angle) * uEmitterSpread, cos(angle * 0.7) * uEmitterSpread);
    vec2 p2 = vec2(cos(angle * 1.3) * uEmitterSpread, -sin(angle) * uEmitterSpread);
    
    vec2 pa = uv - p1;
    vec2 ba = p2 - p1;
    float h = clamp(dot(pa, ba) / max(dot(ba, ba), 1e-5), 0.0, 1.0);
    float d = length(pa - ba * h);
    
    float beam = smoothstep(uBeamWidth, 0.0, d);
    vec3 beamCol = mix(vec3(0.0, 0.9, 1.0), vec3(1.0, 0.1, 0.8), fract(fi * 0.3));
    col += beamCol * beam * (1.0 + 2.0 * audioBoost) * uGlow;
  }
  
  col = col / (1.0 + col);
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);
  
  float alpha = 1.0;
  if (uAlphaMode) {
    alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
  }
  
  gl_FragColor = vec4(col, alpha);
}
