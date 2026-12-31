/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Multi-frequency hanging orbs trace synchronized phase trajectories from overhead pivot points against absolute void.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uOrbCount", "TYPE": "float", "DEFAULT": 14.0, "MIN": 6.0, "MAX": 20.0 }, { "NAME": "uDetune", "TYPE": "float", "DEFAULT": 0.18, "MIN": 0.0, "MAX": 0.6 }, { "NAME": "uOrbSize", "TYPE": "float", "DEFAULT": 0.022, "MIN": 0.008, "MAX": 0.05 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
float sdSegment(vec2 p, vec2 a, vec2 b) {
    vec2 pa = p - a, ba = b - a;
    float h = clamp(dot(pa, ba) / max(dot(ba, ba), 1e-5), 0.0, 1.0);
    return length(pa - ba * h);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float loopProgress = mod(TIME * uSpeed, 8.0) / 8.0;
    float t = loopProgress * 6.2831853;
    float audioMod = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);
    
    vec3 col = vec3(0.0);
    vec2 pivot = vec2(0.0, 0.55);
    
    for (int i = 0; i < 20; i++) {
        if (float(i) >= uOrbCount) continue;
        float fi = float(i);
        float freq = 0.8 + fi * uDetune;
        float angle = 0.45 * sin(t * freq + fi * 0.3) * (1.0 + 0.3 * audioMod);
        float len = 0.4 + 0.02 * sin(fi * 1.5);
        
        vec2 orbPos = pivot + len * vec2(sin(angle), -cos(angle));
        
        float thread = sdSegment(uv, pivot, orbPos);
        float threadGlow = 0.0015 / (thread + 0.001) * 0.4;
        
        float orbDist = length(uv - orbPos);
        float orbGlow = smoothstep(uOrbSize, 0.0, orbDist);
        orbGlow += 0.004 / (orbDist + 0.005);
        
        vec3 orbCol = mix(vec3(0.1, 0.8, 1.0), vec3(0.8, 0.2, 1.0), fract(fi * 0.23));
        orbCol += vec3(1.0) * audioMod * 0.6;
        
        col += vec3(threadGlow) * vec3(0.2, 0.7, 1.0);
        col += orbCol * orbGlow;
    }
    
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    float clip = smoothstep(0.02, 0.08, luma);
    col *= clip;
    
    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
    }
    
    gl_FragColor = vec4(col, alpha);
}
