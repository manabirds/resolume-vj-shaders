/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Nested polygonal neon mirror frames recede infinitely into pitch-black darkness with progressive rotational twist, swept by rhythmic depth waves flaring crisply from outer rim toward the dark core.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uSides", "TYPE": "float", "DEFAULT": 8.0, "MIN": 4.0, "MAX": 10.0 }, { "NAME": "uTwist", "TYPE": "float", "DEFAULT": 0.35, "MIN": -1.5, "MAX": 1.5 }, { "NAME": "uFrameWidth", "TYPE": "float", "DEFAULT": 0.015, "MIN": 0.005, "MAX": 0.04 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    float audioMod = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    
    vec3 col = vec3(0.0);
    
    for (int i = 0; i < 12; i++) {
        float fi = float(i);
        float scale = exp(-fract(fi / 12.0 - t * 0.2) * 2.5);
        float ang = t * uTwist + fi * 0.3;
        float c = cos(ang), s = sin(ang);
        mat2 rot = mat2(c, -s, s, c);
        vec2 p = rot * uv * scale;
        
        float r = length(p);
        float polyDist = abs(r - 0.4);
        float frame = smoothstep(uFrameWidth, 0.0, polyDist);
        
        vec3 frameColor = mix(vec3(0.0, 0.9, 1.0), vec3(0.8, 0.1, 1.0), fi / 12.0);
        col += frameColor * frame * (1.0 + audioMod);
    }
    
    col = col / (1.0 + col);
    float lum = max(col.r, max(col.g, col.b));
    float alpha = uAlphaMode ? clamp(lum, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
