/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "Undulating northern lights aurora curtains with anisotropic FBM noise for Layer 4.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 2.5 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 8.0 }, { "NAME": "uHeight", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.1, "MAX": 0.7 }, { "NAME": "uIntensity", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.4, "MAX": 2.5 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
float noise(vec2 p) {
    return sin(p.x) * cos(p.y);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.785398;
    
    vec2 p = vec2(uv.x * uScale, uv.y * 0.2 + uHeight);
    float n = 0.0;
    
    for (int i = 0; i < 3; i++) {
        p.x += sin(t + p.y * 2.0) * 0.3;
        n += abs(noise(p));
    }
    
    float curtain = smoothstep(0.0, 1.0, uv.y + n * 0.5);
    float kick = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);
    
    vec3 emerald = vec3(0.0, 1.0, 0.6);
    vec3 violet = vec3(0.4, 0.1, 0.9);
    vec3 col = mix(emerald, violet, abs(uv.x)) * curtain * uIntensity * (1.0 + kick);
    
    gl_FragColor = vec4(col, 1.0);
}
