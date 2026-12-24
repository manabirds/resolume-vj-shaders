/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "Sacred geometry kaleidoscopic mandala and infinite polygonal tunnel for main visual loop.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.5, "MAX": 3.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.2, "MAX": 2.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv *= uScale;
    float t = mod(TIME * uSpeed, 8.0) * (2.0 * 3.14159265 / 8.0);
    
    float audio = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);
    float r = length(uv);
    float a = atan(uv.y, uv.x);
    
    int petals = 8;
    a = mod(a, 6.2831853 / float(petals)) - 3.14159265 / float(petals);
    vec2 p = vec2(sin(a), cos(a)) * r;
    
    float z = mod(1.0 / max(r, 0.01) + t + audio * 0.5, 4.0);
    float pattern = abs(sin(p.x * 10.0 + z * 3.14159265));
    
    vec3 col = vec3(0.0);
    col += vec3(0.1, 0.5, 1.0) * (1.0 / (pattern * 5.0 + 0.2)) * uGlow;
    col += vec3(0.8, 0.2, 0.9) * smoothstep(0.5, 0.0, r);
    
    col = col / (col + vec3(1.0));
    gl_FragColor = vec4(col, 1.0);
}
