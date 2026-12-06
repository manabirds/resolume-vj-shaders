/*{ "ISFVSN": "2.0", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "scale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.5 }, { "NAME": "density", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 }, { "NAME": "glow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 }, { "NAME": "pulse", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "twistAngle", "TYPE": "float", "DEFAULT": 0.5, "MIN": -2.0, "MAX": 2.0 } ] }*/

vec3 palette(float t) {
    vec3 a = vec3(0.5, 0.5, 0.5);
    vec3 b = vec3(0.5, 0.5, 0.5);
    vec3 c = vec3(1.0, 1.0, 1.0);
    vec3 d = vec3(0.0, 0.33, 0.67) + hueShift;
    return a + b * cos(6.28318 * (c * t + d));
}

float sdHeart(vec2 p) {
    p.y -= 0.2;
    p.x = abs(p.x);
    if (p.y + p.x > 1.0)
        return sqrt(dot(p - vec2(0.25, 0.75), p - vec2(0.25, 0.75))) - 0.35;
    return sqrt(min(dot(p - vec2(0.0, 1.0), p - vec2(0.0, 1.0)), dot(p - vec2(0.5, 0.5), p - vec2(0.5, 0.5)))) * ((p.x - p.y > 0.0) ? 1.0 : -1.0) - 0.35;
}

float sdStar5(vec2 p, float r, float rf) {
    const vec2 k1 = vec2(0.809016994375, -0.587785252292);
    const vec2 k2 = vec2(-0.309016994375, -0.951056516295);
    p.x = abs(p.x);
    p -= 2.0 * max(dot(k1, p), 0.0) * k1;
    p -= 2.0 * max(dot(k2, p), 0.0) * k2;
    p.x = abs(p.x);
    p.y -= r;
    vec2 ba = rf * vec2(-k1.y, k1.x) - vec2(0, 1);
    float h = clamp(dot(p, ba) / dot(ba, ba), 0.0, r);
    return length(p - ba * h) * sign(p.y * ba.x - p.x * ba.y);
}

void main() {
    vec2 uv = (gl_FragCoord.xy * 2.0 - RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv *= scale;
    
    float t = TIME * speed;
    
    float an = twistAngle * 0.2 * t;
    mat2 rot = mat2(cos(an), -sin(an), sin(an), cos(an));
    uv *= rot;

    vec3 col = vec3(0.02, 0.01, 0.05);

    for(float i=0.0; i<4.0; i++) {
        vec2 p = uv;
        p.y += sin(t * 0.5 + i * 1.5) * 0.3;
        p.x += cos(t * 0.4 + i * 2.0) * 0.3;
        
        float id = mod(i, 2.0);
        float d = (id == 0.0) ? sdHeart(p * (1.0 + 0.2 * sin(t + i))) : sdStar5(p * (1.0 + 0.2 * cos(t + i)), 0.4, 0.5);
        
        vec3 baseCol = palette(t * 0.1 + i * 0.25);
        float glowDist = smoothstep(0.4, 0.0, abs(d));
        
        vec2 lightDir = normalize(vec2(sin(t), cos(t)));
        float spec = smoothstep(0.05, 0.0, d) * (0.5 + 0.5 * dot(p, lightDir));
        
        col += baseCol * glowDist * glow * (1.0 + pulse * 0.5);
        col += vec3(1.0) * spec * glow;
    }

    float wave = sin(uv.x * 3.0 + t) * cos(uv.y * 3.0 - t);
    col += palette(wave + t * 0.05) * 0.2 * glow;

    col = clamp(col, 0.0, 1.0);
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    
    gl_FragColor = vec4(col, alpha);
}