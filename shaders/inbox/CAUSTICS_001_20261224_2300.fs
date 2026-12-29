/*{ "ISFVSN": "2.0", "DESCRIPTION": "Single-pass optical caustics and crystal refraction pattern with chromatic dispersion and audio reaction.", "CREDIT": "Expert VJ", "TYPE": "SOURCE", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 5.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 3.5, "MIN": 1.0, "MAX": 10.0 }, { "NAME": "uWarp", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uDispersion", "TYPE": "float", "DEFAULT": 0.03, "MIN": 0.0, "MAX": 0.15 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.4, "MIN": 0.5, "MAX": 3.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv *= uScale;
    
    float t = mod(TIME * uSpeed * 0.4, 8.0) * 0.78539816;
    float bass = shapeAudio(uAudioLow);
    
    vec2 p = uv;
    for(int i = 0; i < 3; i++) {
        p += sin(p.yx + t + float(i)) * uWarp;
    }
    
    float rVal = sin(p.x + p.y + t);
    float gVal = sin(p.x + p.y + t + uDispersion);
    float bVal = sin(p.x + p.y + t + uDispersion * 2.0);
    
    vec3 col = vec3(
        pow(abs(rVal), -0.5),
        pow(abs(gVal), -0.5),
        pow(abs(bVal), -0.5)
    ) * 0.2 * (1.0 + bass * 2.0);
    
    col *= uGlow;
    col = (1.0 - exp(-col * 1.3));
    gl_FragColor = vec4(col, 1.0);
}
