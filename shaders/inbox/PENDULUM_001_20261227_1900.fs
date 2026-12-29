/*{ "ISFVSN": "2.0", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Glowing golden spheres swing on invisible vertical threads from top anchor points, creating mesmerizing phase-shifted harmonic interference patterns.", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uOrbCount", "TYPE": "float", "DEFAULT": 14.0, "MIN": 6.0, "MAX": 20.0 }, { "NAME": "uDetune", "TYPE": "float", "DEFAULT": 0.18, "MIN": 0.0, "MAX": 0.6 }, { "NAME": "uOrbSize", "TYPE": "float", "DEFAULT": 0.022, "MIN": 0.008, "MAX": 0.05 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * speed, 8.0) * 0.785398;
    vec3 col = vec3(0.0);
    
    float audioShaped = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);
    
    for (int i = 0; i < 20; i++) {
        if (float(i) >= uOrbCount) continue;
        float fi = float(i);
        float freq = 0.8 + fi * uDetune;
        float angle = sin(t * freq + fi * 0.4) * (0.6 + 0.1 * audioShaped);
        
        vec2 pivot = vec2(mix(-0.45, 0.45, fi / max(uOrbCount - 1.0, 1.0)), 0.5);
        vec2 orbPos = pivot + vec2(sin(angle), -cos(angle)) * (0.35 + 0.05 * sin(fi));
        
        // Thread
        float threadDist = abs(uv.x - pivot.x) * step(uv.y, pivot.y) * step(orbPos.y, uv.y);
        float thread = smoothstep(0.002, 0.0, threadDist) * 0.3;
        col += vec3(0.1, 0.2, 0.4) * thread;
        
        // Orb Core
        float d = length(uv - orbPos);
        float orb = smoothstep(uOrbSize, uOrbSize * 0.2, d);
        vec3 orbCol = mix(vec3(0.1, 0.8, 1.0), vec3(0.9, 0.2, 1.0), fract(fi * 0.35));
        orbCol += vec3(audioShaped * 0.5);
        col += orbCol * orb * 1.5;
    }
    
    col = clamp((1.0 - exp(-col * 1.3)), 0.0, 1.0);
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
