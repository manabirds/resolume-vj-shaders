/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] An incandescent star core spins rapidly at the center of pure black space, firing symmetrical rotating lighthouse beams through expanding concentric shockwave rings.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.4, "MIN": 0.0, "MAX": 5.0 }, { "NAME": "uRingFreq", "TYPE": "float", "DEFAULT": 18.0, "MIN": 4.0, "MAX": 40.0 }, { "NAME": "uBeamCount", "TYPE": "float", "DEFAULT": 1.0, "MIN": 1.0, "MAX": 4.0 }, { "NAME": "uBeamTightness", "TYPE": "float", "DEFAULT": 40.0, "MIN": 10.0, "MAX": 120.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    
    float r = length(uv);
    float theta = atan(uv.y, uv.x);
    float lowVal = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    
    float rings = pow(max(sin(r * uRingFreq - t * 4.0), 0.0), 8.0);
    float beam = pow(abs(cos(theta * uBeamCount - t * 2.0)), uBeamTightness);
    float core = 0.05 / (r + 0.01);
    
    vec3 col = vec3(0.0);
    col += vec3(0.0, 0.85, 1.0) * rings * (1.0 + lowVal * 1.5);
    col += vec3(0.9, 0.3, 1.0) * beam * (0.8 + lowVal);
    col += vec3(1.0, 0.95, 0.9) * core * (1.5 + lowVal * 2.0);
    
    col = col / (1.0 + col);
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
