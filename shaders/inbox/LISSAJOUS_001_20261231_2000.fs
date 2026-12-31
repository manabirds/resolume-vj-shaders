/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Luminous Lissajous parametric curves trace complex harmonic orbits with multi-phase afterglow trails glowing against deep negative space.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uFreqA", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 7.0 }, { "NAME": "uFreqB", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 8.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.008, "MIN": 0.002, "MAX": 0.025 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    float audioMod = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);
    
    vec3 col = vec3(0.0);
    float minDist = 10.0;
    
    vec2 prevPos = vec2(0.0);
    for (int i = 0; i < 48; i++) {
        float ft = float(i) / 48.0 * 6.2831853;
        float curveT = t + ft;
        float delta = 0.5 * sin(t * 0.3);
        float x = sin(uFreqA * curveT + delta);
        float y = sin(uFreqB * curveT);
        vec2 pos = vec2(x, y) * 0.42;
        
        if (i > 0) {
            vec2 pa = uv - prevPos;
            vec2 ba = pos - prevPos;
            float h = clamp(dot(pa, ba) / max(dot(ba, ba), 1e-5), 0.0, 1.0);
            float d = length(pa - ba * h);
            minDist = min(minDist, d);
        }
        prevPos = pos;
    }
    
    float glow = uGlow / (minDist * minDist + 0.001);
    glow *= (1.0 + audioMod * 1.5);
    
    col += vec3(0.0, 0.85, 0.95) * glow;
    col += vec3(0.1, 1.0, 0.6) * glow * 0.6;
    col += vec3(1.0) * smoothstep(0.02, 0.0, minDist) * (0.8 + audioMod);
    
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
    }
    
    gl_FragColor = vec4(col, alpha);
}
