/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Polyrhythmic pendulum orbs suspended from top pivots with glowing cores.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uOrbCount", "TYPE": "float", "DEFAULT": 14.0, "MIN": 6.0, "MAX": 20.0 }, { "NAME": "uDetune", "TYPE": "float", "DEFAULT": 0.18, "MIN": 0.0, "MAX": 0.6 }, { "NAME": "uOrbSize", "TYPE": "float", "DEFAULT": 0.022, "MIN": 0.008, "MAX": 0.05 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
float sdSegment(vec2 p, vec2 a, vec2 b) {
    vec2 pa = p - a, ba = b - a;
    float h = clamp(dot(pa, ba) / dot(ba, ba), 0.0, 1.0);
    return length(pa - ba * h);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed * 0.4, 8.0) * 0.78539816;
    
    vec3 col = vec3(0.0);
    vec2 pivot = vec2(0.0, 0.55);
    
    for (int i = 0; i < 20; i++) {
        if (float(i) < uOrbCount) {
            float fi = float(i);
            float freq = 1.0 + fi * uDetune;
            float angle = 0.8 * sin(t * freq + fi * 0.3);
            float lengthStr = 0.75 - fi * 0.015;
            
            vec2 orbPos = pivot + vec2(sin(angle), -cos(angle)) * lengthStr;
            
            float threadDist = sdSegment(uv, pivot, orbPos);
            float thread = smoothstep(0.003, 0.0, threadDist);
            
            float d = length(uv - orbPos);
            float orb = smoothstep(uOrbSize, uOrbSize * 0.2, d);
            float glow = 0.02 / (d + 0.02);
            
            vec3 orbColor = mix(vec3(0.0, 0.9, 1.0), vec3(0.6, 0.1, 1.0), fi / 20.0);
            if (mod(fi, 3.0) == 0.0) orbColor = vec3(1.0, 1.0, 1.0);
            
            col += vec3(0.15, 0.4, 0.7) * thread * 0.6;
            col += orbColor * (orb + glow * 0.5);
        }
    }
    
    float audioBoost = pow(clamp(uAudioMid, 0.0, 1.0), 2.5) * 1.8;
    col += col * audioBoost;
    
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    luma = smoothstep(0.02, 0.08, luma);
    col *= luma;
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
