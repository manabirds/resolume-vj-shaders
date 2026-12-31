/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "DESCRIPTION": "A hyper-dense stellar core emits sweeping high-intensity radiation beams accompanied by outward shockwaves.",
  "INPUTS": [
    {
      "NAME": "speed",
      "TYPE": "float",
      "DEFAULT": 1.4,
      "MIN": 0.0,
      "MAX": 5.0
    },
    {
      "NAME": "uRingFreq",
      "TYPE": "float",
      "DEFAULT": 18.0,
      "MIN": 4.0,
      "MAX": 40.0
    },
    {
      "NAME": "uBeamTightness",
      "TYPE": "float",
      "DEFAULT": 40.0,
      "MIN": 10.0,
      "MAX": 120.0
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
    float loopProgress = mod(TIME * speed, 8.0) / 8.0;
    float t = loopProgress * 6.2831853;
    
    float r = length(uv);
    float theta = atan(uv.y, uv.x);
    
    float bassMod = pow(clamp(audioLow, 0.0, 1.0), 2.5);
    
    float shock = sin(r * uRingFreq - t);
    float rings = pow(max(shock, 0.0), 8.0) * (1.0 + bassMod * 2.0);
    
    float beam = pow(abs(cos(theta - t * 0.5)), uBeamTightness);
    float core = smoothstep(0.1, 0.0, r) * (2.0 + bassMod * 3.0);
    
    vec3 col = vec3(0.0);
    col += vec3(0.0, 0.8, 1.0) * rings;
    col += vec3(0.6, 0.9, 1.0) * beam;
    col += vec3(1.0) * core;
    
    col = col / (1.0 + col);
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
