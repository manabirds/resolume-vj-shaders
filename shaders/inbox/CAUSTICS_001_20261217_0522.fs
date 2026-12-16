/*{ "ISFVSN": "2.0", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 5.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 3.5, "MIN": 1.0, "MAX": 10.0 }, { "NAME": "uWarp", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uDispersion", "TYPE": "float", "DEFAULT": 0.03, "MIN": 0.0, "MAX": 0.15 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.4, "MIN": 0.5, "MAX": 3.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
    float audio = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    
    vec2 p = uv * uScale;
    vec2 tc = vec2(cos(t), sin(t)) * 0.2;
    
    vec2 pR = p + tc + vec2(uDispersion, 0.0);
    vec2 pG = p + tc;
    vec2 pB = p + tc - vec2(uDispersion, 0.0);
    
    for(int i = 0; i < 3; i++) {
        pR += cos(pR.yx + t + audio) * uWarp;
        pG += cos(pG.yx + t + audio) * uWarp;
        pB += cos(pB.yx + t + audio) * uWarp;
    }
    
    float dR = abs(sin(pR.x + pR.y));
    float dG = abs(sin(pG.x + pG.y));
    float dB = abs(sin(pB.x + pB.y));
    
    float rCol = pow(1.0 / (dR + 0.02), uGlow);
    float gCol = pow(1.0 / (dG + 0.02), uGlow);
    float bCol = pow(1.0 / (dB + 0.02), uGlow);
    
    vec3 col = vec3(rCol, gCol, bCol) * 0.25;
    col *= (1.0 + audio * 1.5);
    col = clamp(col, 0.0, 1.0);
    
    gl_FragColor = vec4(col, 1.0);
}
