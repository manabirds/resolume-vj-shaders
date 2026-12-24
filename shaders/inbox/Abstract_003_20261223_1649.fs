/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "Vibrant swirling neon liquid ribbons and domain-warped aurora waves for Layer 4.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.5, "MIN": 1.0, "MAX": 6.0 }, { "NAME": "uWarp", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.2, "MAX": 3.0 }, { "NAME": "uAudioMed", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    
    float loopProgress = mod(TIME * uSpeed, 8.0) / 8.0;
    float t = loopProgress * 6.2831853;
    float audioMed = pow(clamp(uAudioMed, 0.0, 1.0), 2.5);
    
    vec2 p = uv * uScale;
    p.x += sin(p.y + t) * uWarp;
    p.y += cos(p.x - t) * uWarp;
    
    float wave1 = sin(p.x * 3.0 + t);
    float wave2 = cos(p.y * 3.0 - t);
    float combined = sin(wave1 + wave2 + audioMed * 2.0);
    
    vec3 col = vec3(0.0);
    col.r = sin(combined + 0.0) * 0.5 + 0.5;
    col.g = sin(combined + 2.094) * 0.5 + 0.5;
    col.b = sin(combined + 4.188) * 0.5 + 0.5;
    
    col *= 1.2;
    gl_FragColor = vec4(col, 1.0);
}
