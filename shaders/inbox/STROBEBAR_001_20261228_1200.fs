/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Symmetric architectural clusters of stage blinder strobe units pulse sharp warm-white energy across dark stage edges.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uDotDensity", "TYPE": "float", "DEFAULT": 12.0, "MIN": 4.0, "MAX": 30.0 },
    { "NAME": "uStrobeDuty", "TYPE": "float", "DEFAULT": 0.3, "MIN": 0.05, "MAX": 0.45 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
    
    float ax = abs(uv.x);
    float bar = smoothstep(0.02, 0.0, abs(ax - 0.7));
    
    float cellId = floor(uv.y * uDotDensity);
    float cellHash = fract(sin(cellId * 127.1) * 43758.5453);
    float strobe = step(1.0 - uStrobeDuty, fract(t * 2.0 + cellHash));
    
    float audioMod = pow(clamp(audioBass + uAudioLow, 0.0, 1.0), 2.5);
    
    vec3 col = vec3(1.0, 0.9, 0.7) * bar * strobe * (1.0 + audioMod * 2.0) * uGlow;
    
    float lum = dot(col, vec3(0.2126, 0.7152, 0.0722));
    float alpha = clamp(lum * 1.5, 0.0, 1.0);
    
    gl_FragColor = vec4(col, alpha);
}
