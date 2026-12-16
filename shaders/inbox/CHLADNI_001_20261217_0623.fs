/*{ "ISFVSN": "2.0", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uModeN", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 12.0 }, { "NAME": "uModeM", "TYPE": "float", "DEFAULT": 5.0, "MIN": 1.0, "MAX": 12.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 3.0 }, { "NAME": "uLineWidth", "TYPE": "float", "DEFAULT": 0.03, "MIN": 0.005, "MAX": 0.1 }, { "NAME": "uAudioSub", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv *= uScale * 3.14159;
    
    float t = mod(TIME * uSpeed, 8.0) * (6.2831853 / 8.0);
    float audioMod = pow(clamp(uAudioSub, 0.0, 1.0), 2.5);
    
    float n = uModeN + audioMod * 2.0;
    float m = uModeM;
    
    float f = 1.0 * sin(n * uv.x) * sin(m * uv.y) + 1.0 * sin(m * uv.x) * sin(n * uv.y);
    float line = smoothstep(uLineWidth, 0.0, abs(f));
    
    vec3 col = vec3(0.0, 1.0, 0.8) * line * 1.5;
    col += vec3(0.8, 0.0, 1.0) * line * 0.5;
    
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}
