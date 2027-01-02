/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Interwoven parametric Lissajous curves glide silently through pitch-black space as blazing lead beads pull delicate fading multi-phase ribbon trails that continuously retie into new harmonic knots.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uFreqA", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 7.0 }, { "NAME": "uFreqB", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 8.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.008, "MIN": 0.002, "MAX": 0.025 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    float audioMod = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);
    
    vec3 col = vec3(0.0);
    float minDist = 10.0;
    
    for (int i = 0; i < 48; i++) {
        float fi = float(i) / 48.0;
        float pt = t - fi * 1.5;
        vec2 p = vec2(
            0.45 * sin(uFreqA * pt + audioMod),
            0.45 * sin(uFreqB * pt + 1.57)
        );
        float d = length(uv - p);
        minDist = min(minDist, d);
    }
    
    float intensity = uGlow / (minDist * minDist + 0.001);
    col = vec3(0.0, 0.9, 1.0) * intensity * (1.0 + audioMod);
    col += vec3(0.8, 0.2, 0.9) * (intensity * 0.5);
    
    col = col / (1.0 + col);
    float lum = max(col.r, max(col.g, col.b));
    float alpha = uAlphaMode ? clamp(lum, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
