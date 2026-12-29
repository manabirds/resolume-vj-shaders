/*{ "ISFVSN": "2.0", "DESCRIPTION": "Undulating northern lights aurora curtains immersive main loop visual.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 2.5 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 8.0 }, { "NAME": "uHeight", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.1, "MAX": 0.7 }, { "NAME": "uIntensity", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.4, "MAX": 2.5 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
float noise(vec2 p) {
    return fract(sin(dot(p, vec2(17.13, 37.71))) * 43758.5453);
}

float fbm(vec2 p) {
    float v = 0.0;
    float a = 0.5;
    for(int i = 0; i < 3; i++) {
        v += a * noise(p);
        p *= 2.0;
        a *= 0.5;
    }
    return v;
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed * 0.3, 8.0) * 0.785398;
    vec2 tCircle = vec2(cos(t), sin(t));
    
    vec2 p = vec2(uv.x * uScale + tCircle.x, uv.y * 0.2 + tCircle.y * 0.2);
    float n = fbm(p);
    
    float curtain = smoothstep(uHeight, uHeight + 0.4, uv.y + n * 0.4);
    float shimmer = sin(uv.x * 20.0 + tCircle.x * 10.0) * 0.5 + 0.5;
    
    float audioP = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);
    float inten = curtain * (0.5 + shimmer * 0.5) * uIntensity * (1.0 + audioP);
    
    vec3 col = vec3(0.0);
    vec3 emerald = vec3(0.0, 0.9, 0.5);
    vec3 cyan = vec3(0.0, 0.6, 1.0);
    vec3 violet = vec3(0.5, 0.1, 0.8);
    
    col = mix(emerald, cyan, n);
    col = mix(col, violet, uv.y + 0.5);
    col *= inten;
    
    col = (1.0 - exp(-col * 1.3));
    gl_FragColor = vec4(col, 1.0);
}
