/*{ "ISFVSN": "2.0", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "zoom", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 }, { "NAME": "roughness", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.1, "MAX": 1.5 } ] }*/

uniform vec2 RENDERSIZE;
uniform float TIME;
uniform float speed;
uniform float hueShift;
uniform float zoom;
uniform float roughness;
uniform float glowIntensity;

float hash(vec2 p) {
    return fract(sin(dot(p, vec2(12.9898, 78.233))) * 43758.5453);
}

float noise(vec2 p) {
    vec2 i = floor(p);
    vec2 f = fract(p);
    f = f * f * (3.0 - 2.0 * f);
    float mix1 = mix(hash(i + vec2(0.0, 0.0)), hash(i + vec2(1.0, 0.0)), f.x);
    float mix2 = mix(hash(i + vec2(0.0, 1.0)), hash(i + vec2(1.0, 1.0)), f.x);
    return mix(mix1, mix2, f.y);
}

float sdBox(vec3 p, vec3 b) {
    vec3 d = abs(p) - b;
    return min(max(d.x, max(d.y, d.z)), 0.0) + length(max(d, 0.0));
}

float map(vec3 p) {
    float t = TIME * speed * 0.5;
    p.z += t;
    vec3 q = mod(p, 4.0) - 2.0;
    float box = sdBox(q, vec3(0.8, 1.2 * roughness, 0.8));
    float channels = sin(p.x * 2.0) * cos(p.y * 2.0) * 0.2;
    return box + channels;
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv *= zoom;
    
    vec3 ro = vec3(0.0, 0.0, -2.0);
    vec3 rd = normalize(vec3(uv, 1.0));
    
    float d = 0.0;
    float acc = 0.0;
    for(int i = 0; i < 48; i++) {
        vec3 p = ro + rd * d;
        float curr = map(p);
        if(curr < 0.001 || d > 20.0) break;
        d += curr;
        acc += 1.0;
    }
    
    float shade = 1.0 - (d / 20.0);
    shade = clamp(shade, 0.0, 1.0);
    
    vec3 col = vec3(shade * glowIntensity);
    col = mix(col, vec3(col.r * 0.8, col.g * 0.9, col.b * 1.1), hueShift);
    col *= (1.0 - dot(uv, uv) * 0.5);
    
    float alpha = dot(col, vec3(0.299, 0.587, 0.114));
    gl_FragColor = vec4(col, alpha);
}