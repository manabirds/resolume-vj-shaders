/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Symmetric arrays of laser beams shoot upward from bottom-edge emitters, fanning out into intense volumetric cones of light.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uEmitterCount", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 8.0 },
    { "NAME": "uFanSpread", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "uBeamDensity", "TYPE": "float", "DEFAULT": 7.0, "MIN": 3.0, "MAX": 14.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    
    float t = mod(TIME * uSpeed * 0.6, 8.0) * 0.78539816;
    vec2 tCircle = vec2(cos(t), sin(t));
    
    float high = pow(clamp(uAudioHigh, 0.0, 1.0), 2.5);
    
    vec2 p = vec2(abs(uv.x), uv.y + 0.5);
    vec3 col = vec3(0.0);
    
    for (int i = 0; i < 4; i++) {
        if (float(i) * 2.0 >= uEmitterCount) continue;
        
        float emitterX = 0.15 * float(i) + 0.1;
        vec2 emitterPos = vec2(emitterX, 0.0);
        
        vec2 dir = p - emitterPos;
        float angle = atan(dir.x, dir.y);
        float r = length(dir);
        
        float beam = sin(angle * uBeamDensity + tCircle.x * 3.0 + float(i));
        beam = pow(clamp(beam, 0.0, 1.0), 16.0);
        
        float spreadMask = smoothstep(uFanSpread, 0.0, abs(angle));
        float attenuation = 1.0 / (r * 2.0 + 0.2);
        
        vec3 beamColor = mix(vec3(0.0, 1.0, 0.7), vec3(0.1, 0.5, 1.0), float(i) / 4.0);
        col += beamColor * beam * spreadMask * attenuation * (1.0 + high * 2.0);
    }
    
    // Black floor clipping
    float lum = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, lum);
    
    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    }
    
    gl_FragColor = vec4(col, alpha);
}
