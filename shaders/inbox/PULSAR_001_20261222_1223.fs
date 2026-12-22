/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Pulsar Shockwave Ring Rig",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.4, "MIN": 0.0, "MAX": 5.0 },
    { "NAME": "uRingFreq", "TYPE": "float", "DEFAULT": 18.0, "MIN": 4.0, "MAX": 40.0 },
    { "NAME": "uBeamCount", "TYPE": "float", "DEFAULT": 1.0, "MIN": 1.0, "MAX": 4.0 },
    { "NAME": "uBeamTightness", "TYPE": "float", "DEFAULT": 40.0, "MIN": 10.0, "MAX": 120.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float r = length(uv);
    float theta = atan(uv.y, uv.x);
    
    float t = mod(TIME * uSpeed, 8.0) * (6.2831853 / 8.0);
    float kick = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    
    // Outward concentric shockwaves
    float s = sin(r * uRingFreq - TIME * uSpeed * 4.0);
    float shock = pow(max(s, 0.0), 8.0) * smoothstep(1.2, 0.05, r);
    
    // Symmetric rotating beams
    float rot = TIME * uSpeed * 0.5;
    float beams = pow(abs(cos((theta - rot) * uBeamCount)), uBeamTightness) * smoothstep(1.1, 0.0, r);
    
    // Star core glow
    float core = 0.02 / (r + 0.02);
    
    vec3 col = vec3(0.0);
    col += vec3(0.1, 0.8, 1.0) * shock * 2.0;
    col += vec3(0.7, 0.9, 1.0) * beams * 2.5;
    col += vec3(1.0, 1.0, 1.0) * core * (1.0 + kick * 3.0);
    
    // ACES Tonemap
    col = (col * (2.51 * col + 0.03)) / (col * (2.43 * col + 0.59) + 0.14);
    float luma = max(col.r, max(col.g, col.b));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = uAlphaMode ? clamp(luma * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
