/*{ "ISFVSN": "2.0", "DESCRIPTION": "High-detail Sci-Fi Mecha lock-on reticles and energy pulse waves.", "TYPE": "FF_SOURCE", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uRadius", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.1, "MAX": 0.8 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
#define TWO_PI 6.28318530718

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float r = length(uv);
    float theta = atan(uv.y, uv.x);
    float t = mod(TIME * uSpeed, 8.0) / 8.0 * TWO_PI;
    
    float audio = pow(clamp(uAudioHigh, 0.0, 1.0), 2.5);
    
    float reticle = abs(r - uRadius);
    float ring = smoothstep(0.01, 0.002, reticle);
    
    float segments = step(0.5, fract(theta * 3.0 + t));
    
    vec3 col = vec3(1.0, 0.2, 0.4) * ring * segments * uGlow * (1.0 + audio * 2.0);
    col += vec3(0.0, 0.9, 1.0) * smoothstep(0.005, 0.001, abs(uv.x)) * 0.2;
    
    gl_FragColor = vec4(col, 1.0);
}
