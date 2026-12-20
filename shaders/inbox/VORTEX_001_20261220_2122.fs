/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "Logarithmic spiral plasma vortex main visual loop", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uArms", "TYPE": "float", "DEFAULT": 4.0, "MIN": 2.0, "MAX": 8.0 }, { "NAME": "uSpiral", "TYPE": "float", "DEFAULT": 3.5, "MIN": 1.0, "MAX": 8.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.3, "MIN": 0.4, "MAX": 2.8 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
float hash(vec2 p) {
    return fract(sin(dot(p, vec2(127.1, 311.7))) * 43758.5453123);
}

float noise(vec2 p) {
    vec2 i = floor(p);
    vec2 f = fract(p);
    f = f * f * (3.0 - 2.0 * f);
    float a = hash(i);
    float b = hash(i + vec2(1.0, 0.0));
    float c = hash(i + vec2(0.0, 1.0));
    float d = hash(i + vec2(1.0, 1.0));
    return mix(mix(a, b, f.x), mix(c, d, f.x), f.y);
}

float fbm(vec2 p) {
    float v = 0.0;
    float a = 0.5;
    for (int i = 0; i < 4; i++) {
        v += a * noise(p);
        p *= 2.0;
        a *= 0.5;
    }
    return v;
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float loopProgress = mod(TIME * uSpeed * 0.15, 8.0) / 8.0;
    float t = loopProgress * 6.2831853;
    
    float r = length(uv);
    float theta = atan(uv.y, uv.x);
    
    float audioDrive = pow(clamp(uAudioLow + audioBass, 0.0, 1.0), 2.5);
    
    float logR = log(max(r, 0.001));
    float spiralCoord = logR * uSpiral - theta * uArms + cos(t) * 1.5;
    
    vec2 p = vec2(spiralCoord, theta + sin(t) * 0.5);
    float n = fbm(p * 2.0);
    float plasma = pow(1.0 - abs(n * 2.0 - 1.0), 2.5);
    
    float corePulse = (0.5 + 0.5 * audioDrive) / (r * 3.0 + 0.2);
    
    vec3 col = vec3(0.0);
    vec3 cyan = vec3(0.0, 0.9, 1.0);
    vec3 sapphire = vec3(0.05, 0.2, 0.7);
    vec3 violet = vec3(0.4, 0.1, 0.8);
    vec3 gold = vec3(1.0, 0.7, 0.2);
    
    col += sapphire * plasma * uGlow;
    col += cyan * pow(plasma, 2.0) * corePulse * 1.5;
    col += violet * (1.0 - smoothstep(0.0, 1.0, r)) * 0.8;
    col += gold * pow(corePulse, 1.5) * (0.5 + 0.5 * sin(t));
    
    col = clamp(col, 0.0, 1.0);
    gl_FragColor = vec4(col, 1.0);
}
