/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "Swirling neon plasma ribbons twist rapidly in a high-saturation psychedelic fluid displacement.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.5, "MAX": 3.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uAudioMed", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv *= uScale;
    float t = mod(TIME * uSpeed, 8.0) * 0.785398;
    
    float r = length(uv);
    float theta = atan(uv.y, uv.x);
    
    float med = pow(clamp(uAudioMed, 0.0, 1.0), 2.0);
    
    vec2 p = uv;
    for(int i = 1; i < 4; i++) {
        float fi = float(i);
        p += vec2(sin(p.y * fi + t + med), cos(p.x * fi - t)) / fi;
    }
    
    float v = sin(p.x * 4.0 + t) + cos(p.y * 4.0 - t) + sin(r * 6.0 - t * 2.0);
    v = sin(v * 2.0 + t);
    
    vec3 col = vec3(0.5 + 0.5 * sin(v + vec3(0.0, 2.0, 4.0)));
    col *= uGlow * (1.2 - r * 0.3);
    col = acesApprox(col);
    
    gl_FragColor = vec4(col, 1.0);
}
