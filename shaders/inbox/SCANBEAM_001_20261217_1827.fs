/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Sweeping laser scan beams with additive glow overlay",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 5.0 },
    { "NAME": "uBeamCount", "TYPE": "float", "DEFAULT": 6.0, "MIN": 1.0, "MAX": 16.0 },
    { "NAME": "uSpread", "TYPE": "float", "DEFAULT": 0.65, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uSharpness", "TYPE": "float", "DEFAULT": 18.0, "MIN": 4.0, "MAX": 40.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * (6.2831853 / 8.0);
    float kick = pow(clamp(max(uAudioLow, audioBass), 0.0, 1.0), 2.5);
    
    vec3 col = vec3(0.0);
    int beams = int(uBeamCount);
    for (int i = 0; i < 16; i++) {
        if (i >= beams) break;
        float fi = float(i) / uBeamCount;
        float angle = sin(t + fi * 6.28318) * uSpread;
        vec2 dir = vec2(cos(angle), sin(angle));
        vec2 normal = vec2(-dir.y, dir.x);
        
        float dist = abs(dot(uv, normal));
        float beam = exp(-dist * (uSharpness + kick * 12.0));
        float halo = exp(-dist * (uSharpness * 0.15)) * 0.25;
        
        vec3 beamCol = 0.5 + 0.5 * cos(fi * 4.0 + t + vec3(0.0, 2.0, 4.0) + hueShift * 6.28318);
        col += beamCol * (beam + halo);
    }
    
    // ACES tonemapping
    col = (col * (2.51 * col + 0.03)) / (col * (2.43 * col + 0.59) + 0.14);
    float luma = max(col.r, max(col.g, col.b));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
