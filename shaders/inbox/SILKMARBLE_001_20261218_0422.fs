/*{ "ISFVSN": "2.0", "CATEGORIES": [ "SILKMARBLE" ], "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.0, "MIN": 0.5, "MAX": 6.0 }, { "NAME": "uWarpDepth", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.2, "MAX": 3.5 }, { "NAME": "uSheen", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.2, "MIN": 0.0, "MAX": 1.0 } ] }*/
float random(in vec2 st) {
    return fract(sin(dot(st.xy, vec2(12.9898, 78.233))) * 43758.5453123);
}

float noise(in vec2 st) {
    vec2 i = floor(st);
    vec2 f = fract(st);
    float a = random(i);
    float b = random(i + vec2(1.0, 0.0));
    float c = random(i + vec2(0.0, 1.0));
    float d = random(i + vec2(1.0, 1.0));
    vec2 u = f * f * (3.0 - 2.0 * f);
    return mix(a, b, u.x) + (c - a) * u.y * (1.0 - u.x) + (d - b) * u.x * u.y;
}

float fbm(in vec2 st) {
    float value = 0.0;
    float amplitude = 0.5;
    for (int i = 0; i < 4; i++) {
        value += amplitude * noise(st);
        st *= 2.0;
        amplitude *= 0.5;
    }
    return value;
}

vec3 cosPalette(float t, vec3 a, vec3 b, vec3 c, vec3 d) {
    return a + b * cos(6.28318 * (c * t + d));
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    vec2 p = uv * uScale;
    
    float tVal = mod(TIME * uSpeed, 8.0) * 0.785398;
    vec2 tVec = vec2(cos(tVal), sin(tVal));
    
    vec2 q = vec2(fbm(p + tVec * 0.5), fbm(p + vec2(5.2, 1.3)));
    vec2 r = vec2(fbm(p + uWarpDepth * q + tVec), fbm(p + uWarpDepth * q + vec2(8.3, 2.8)));
    float f = fbm(p + r);
    
    vec3 color = cosPalette(f + hueShift + length(q)*0.2, 
        vec3(0.5, 0.4, 0.6), 
        vec3(0.5, 0.4, 0.4), 
        vec3(1.0, 1.0, 1.0), 
        vec3(0.0, 0.33, 0.67)
    );
    
    float spec = pow(clamp(length(r), 0.0, 1.0), 2.0) * uSheen;
    float audioSurge = pow(clamp(uAudioLow + audioBass, 0.0, 1.0), 2.5);
    color += vec3(spec * 0.8) + vec3(audioSurge * 0.5);
    
    gl_FragColor = vec4(color, 1.0);
}
