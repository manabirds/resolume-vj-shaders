/*{ "ISFVSN": "2.0", "DESCRIPTION": "Flashy Sci-Fi Mecha and Reactor Core visual with rotating gear elements.", "TYPE": "FF_SOURCE", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uGears", "TYPE": "float", "DEFAULT": 6.0, "MIN": 3.0, "MAX": 12.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.2, "MAX": 2.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
#define TWO_PI 6.28318530718

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float r = length(uv);
    float theta = atan(uv.y, uv.x);
    float t = mod(TIME * uSpeed, 8.0) / 8.0 * TWO_PI;
    
    float audio = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);
    
    float gear = sin(theta * uGears + t) * 0.05 + 0.3;
    float ring = smoothstep(gear + 0.01, gear, r) - smoothstep(gear, gear - 0.01, r);
    
    float core = smoothstep(0.15 + audio * 0.05, 0.0, r);
    
    vec3 col = vec3(0.0);
    col += vec3(0.0, 0.9, 1.0) * ring * uGlow;
    col += vec3(1.0, 0.3, 0.8) * core * (1.5 + audio);
    col += vec3(0.1, 0.2, 0.3) * (1.0 - smoothstep(0.4, 0.5, r));
    
    gl_FragColor = vec4(col, 1.0);
}
