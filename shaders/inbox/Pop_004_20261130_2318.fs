/*{ "ISFVSN": "2.0", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.1, "MAX": 1.5 }, { "NAME": "count", "TYPE": "float", "DEFAULT": 5.0, "MIN": 1.0, "MAX": 10.0 }, { "NAME": "size", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.1, "MAX": 1.0 } ] }*/

vec3 hsv2rgb(vec3 c) {
    vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
    vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
    return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

float sdHeart(vec2 p, float s) {
    p.y -= s * 0.3;
    p.x = abs(p.x);
    if (p.y + p.x > s * 1.5) {
        return length(p - vec2(0.0, s * 1.5)) - s * 0.5;
    }
    vec2 a = vec2(-s * 0.5, s * 0.5);
    vec2 b = vec2(0.0, -s * 0.5);
    vec2 pa = p - a, ba = b - a;
    float h = clamp(dot(pa, ba) / dot(ba, ba), 0.0, 1.0);
    float d = length(pa - ba * h);
    return (p.x + p.y > 0.0) ? d : -d;
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = TIME * speed;
    vec3 col = vec3(0.0);
    float alpha = 0.0;

    for (float i = 0.0; i < 10.0; i++) {
        if (i >= count) break;
        float id = i + 1.0;
        float phase = t * 1.5 + id * 1.618;
        float scale = size * (0.5 + 0.5 * sin(phase * 0.5));
        vec2 offset = vec2(sin(id * 2.4 + t * 0.3), cos(id * 1.7 - t * 0.4)) * 0.3;
        
        vec2 p = uv - offset;
        float d = sdHeart(p, scale);
        
        float glow = smoothstep(0.15, 0.0, abs(d));
        float core = smoothstep(0.02, 0.0, d);
        
        float hAngle = fract(hueShift + id * 0.15 + t * 0.05);
        vec3 neonCol = hsv2rgb(vec3(hAngle, 0.9, 1.0));
        
        col += (neonCol * glow * 0.7 + vec3(1.0) * core) * glowIntensity;
        alpha = max(alpha, glow + core);
    }

    col = clamp(col, 0.0, 1.0);
    alpha = clamp(alpha, 0.0, 1.0);
    gl_FragColor = vec4(col * alpha, alpha);
}