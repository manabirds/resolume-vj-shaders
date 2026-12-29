/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "A hyper-dense star core sweeps twin relativistic lighthouse cones through concentric magnetic shockwave rings, leaving wide pitch-black margins around the spinning magnetar. [Layer3 / Blend: Add or Screen]", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.4, "MIN": 0.0, "MAX": 5.0 }, { "NAME": "uRingFreq", "TYPE": "float", "DEFAULT": 18.0, "MIN": 4.0, "MAX": 40.0 }, { "NAME": "uBeamCount", "TYPE": "float", "DEFAULT": 1.0, "MIN": 1.0, "MAX": 4.0 }, { "NAME": "uBeamTightness", "TYPE": "float", "DEFAULT": 40.0, "MIN": 10.0, "MAX": 120.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float r = length(uv);
    float theta = atan(uv.y, uv.x);
    float t = mod(TIME * uSpeed, 8.0);
    float audioBoost = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    
    vec3 col = vec3(0.0);
    
    float rings = sin(r * uRingFreq - t * 6.2831853);
    rings = pow(max(rings, 0.0), 8.0) * smoothstep(0.8, 0.1, r);
    col += vec3(0.1, 0.6, 1.0) * rings * (1.0 + 2.0 * audioBoost);
    
    float rot = theta - t * 3.14159265;
    float beams = pow(abs(cos(rot * uBeamCount)), uBeamTightness) * smoothstep(0.9, 0.0, r);
    col += vec3(0.8, 0.9, 1.0) * beams * (1.5 + audioBoost);
    
    float core = smoothstep(0.1, 0.0, r) * (2.0 + 3.0 * audioBoost);
    col += vec3(1.0) * core;
    
    col = (1.0 - exp(-col * 1.3));
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
