/*{ "ISFVSN": "2.0", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 5.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 3.5, "MIN": 1.0, "MAX": 10.0 }, { "NAME": "uWarp", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uDispersion", "TYPE": "float", "DEFAULT": 0.03, "MIN": 0.0, "MAX": 0.15 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.4, "MIN": 0.5, "MAX": 3.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
void main() {
    vec2 uv = gl_FragCoord.xy / RENDERSIZE.xy;
    vec2 p = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    p *= uScale;
    
    float t = mod(TIME * uSpeed * 0.2, 8.0) * (6.2831853 / 8.0);
    float audioBoost = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    
    vec2 q = p;
    for (float i = 1.0; i < 4.0; i++) {
        p.x += sin(p.y + t * i) * 0.5 / i + audioBoost;
        p.y += cos(p.x - t * i) * 0.5 / i;
    }
    
    float d = abs(sin(p.x + p.y));
    
    // Chromatic dispersion offsets
    float rVal = pow(1.0 / (abs(d - uDispersion) + 0.01), uGlow);
    float gVal = pow(1.0 / (abs(d) + 0.01), uGlow);
    float bVal = pow(1.0 / (abs(d + uDispersion) + 0.01), uGlow);
    
    vec3 col = vec3(rVal, gVal, bVal) * 0.15;
    col = clamp(col, 0.0, 1.0);
    
    gl_FragColor = vec4(col, 1.0);
}
