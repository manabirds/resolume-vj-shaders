/*{ "ISFVSN": "2.0", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "burstDensity", "TYPE": "float", "DEFAULT": 5.0, "MIN": 1.0, "MAX": 10.0 }, { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 1.5 }, { "NAME": "starSize", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.1, "MAX": 1.0 } ] }*/

vec3 rainbow(float t) {
    vec3 c = cos(t * 6.28318 + vec3(0.0, 2.094, 4.188)) * 0.5 + 0.5;
    return c;
}

float sdStar4(vec2 p, float r, float rf) {
    const vec2 k1 = vec2(0.809016994375, -0.587785252292);
    const vec2 k2 = vec2(-k1.x,k1.y);
    p.x = abs(p.x);
    p.y = abs(p.y);
    p -= 2.0 * max(dot(k1, p), 0.0) * k1;
    p -= 2.0 * max(dot(k2, p), 0.0) * k2;
    p.x = abs(p.x);
    p.y = abs(p.y);
    p.y -= r;
    vec2 ba = rf * vec2(-k1.y, k1.x) - vec2(0, 1);
    float h = clamp(dot(p, ba) / dot(ba, ba), 0.0, r);
    return length(p - ba * h) * sign(p.y * ba.x - p.x * ba.y);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    vec3 col = vec3(0.0);
    float t = TIME * speed * 0.5;
    
    for (float i = 0.0; i < 8.0; i++) {
        float id = i + 1.0;
        float phase = fract(t * 0.2 + id * 0.125);
        float scale = mix(0.1, 2.5, phase);
        float alphaFade = sin(phase * 3.14159);
        
        float angle = id * 2.4 + t * 0.1;
        mat2 rot = mat2(cos(angle), -sin(angle), sin(angle), cos(angle));
        vec2 p = rot * uv;
        
        float d = sdStar4(p / scale, starSize, starSize * 0.4) * scale;
        float glow = 0.01 / (abs(d) + 0.01);
        
        vec3 starCol = rainbow(id / 8.0 + hueShift + t * 0.05);
        col += starCol * glow * alphaFade * glowIntensity;
    }
    
    col = clamp(col, 0.0, 1.0);
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}