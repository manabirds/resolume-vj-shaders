/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "Vast interstellar gas clouds billow across the full frame, glowing with ionized magenta and teal filaments interspersed with stardust.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.2, "MIN": 0.8, "MAX": 6.0 }, { "NAME": "uDensity", "TYPE": "float", "DEFAULT": 1.3, "MIN": 0.4, "MAX": 2.5 }, { "NAME": "uStarfield", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
float noise(vec2 p) {
    return fract(sin(dot(p, vec2(12.9898, 78.233))) * 43758.5453);
}

float fbm(vec2 p) {
    float v = 0.0;
    float a = 0.5;
    for (int i = 0; i < 4; i++) {
        v += a * noise(p);
        p = p * 2.0;
        a *= 0.5;
    }
    return v;
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = TIME * uSpeed * 0.2;
    vec2 p = uv * uScale + vec2(t, t * 0.5);
    
    float n1 = fbm(p);
    float n2 = fbm(p * 1.5 - t);
    float ridged = pow(1.0 - abs(n1 - n2), 3.0) * uDensity;
    
    vec3 col = vec3(0.05, 0.02, 0.15) + vec3(0.0, 0.5, 0.8) * ridged;
    col += vec3(0.8, 0.1, 0.6) * pow(n2, 2.0) * 0.7;
    
    float star = step(0.98, noise(uv * 120.0 + t)) * uStarfield;
    col += vec3(1.0, 0.95, 0.8) * star;
    
    float audioBoost = pow(clamp(uAudioLow, 0.0, 1.0), 2.5) * 0.5;
    col += vec3(0.2, 0.6, 1.0) * audioBoost;
    
    col = col / (1.0 + col);
    gl_FragColor = vec4(col, 1.0);
}
