/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Polyrhythmic pendulum orbs alternative configuration with high-contrast neon glows.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uOrbCount", "TYPE": "float", "DEFAULT": 16.0, "MIN": 6.0, "MAX": 20.0 }, { "NAME": "uDetune", "TYPE": "float", "DEFAULT": 0.15, "MIN": 0.0, "MAX": 0.6 }, { "NAME": "uOrbSize", "TYPE": "float", "DEFAULT": 0.02, "MIN": 0.008, "MAX": 0.05 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.xy.x, RENDERSIZE.xy.y);
    uv.y += 0.3;
    
    float t = mod(TIME * uSpeed * 0.785398, 6.2831853);
    float audioMod = pow(clamp(uAudioMid, 0.0, 1.0), 2.5) * 0.5;
    
    vec3 col = vec3(0.0);
    
    for (int i = 0; i < 20; i++) {
        if (float(i) >= uOrbCount) continue;
        float fi = float(i);
        float freq = 0.8 + fi * uDetune;
        float angle = cos(t * freq) * 0.7;
        
        vec2 pivot = vec2((fi - uOrbCount * 0.5) * 0.05, 0.5);
        vec2 orbPos = pivot + vec2(sin(angle), -cos(angle)) * 0.8;
        
        vec2 pa = uv - pivot, ba = orbPos - pivot;
        float h = clamp(dot(pa, ba) / dot(ba, ba), 0.0, 1.0);
        float dThread = length(pa - ba * h);
        float thread = smoothstep(0.002, 0.0005, dThread);
        
        float dOrb = length(uv - orbPos);
        float orb = smoothstep(uOrbSize + audioMod * 0.01, uOrbSize * 0.4, dOrb);
        
        vec3 orbCol = mix(vec3(1.0, 0.2, 0.5), vec3(0.1, 0.9, 1.0), fi / 20.0);
        col += vec3(0.2, 0.1, 0.4) * thread * 0.4;
        col += orbCol * orb * (1.6 + audioMod);
    }
    
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
