/*{ "ISFVSN": "2.0", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "density", "TYPE": "float", "DEFAULT": 5.0, "MIN": 1.0, "MAX": 10.0 }, { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 1.5 }, { "NAME": "starSize", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.1, "MAX": 1.0 } ] }*/

vec3 hsv2rgb(vec3 c) {
    vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
    vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
    return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

float starSDF(vec2 p, float r, int n, float m) {
    float an = 3.14159265 / float(n);
    float en = 3.14159265 / m;
    vec2 acs = vec2(cos(an), sin(an));
    vec2 ecs = vec2(cos(en), sin(en));
    float bn = mod(atan(p.x, p.y), 2.0 * an) - an;
    p = length(p) * vec2(cos(bn), abs(sin(bn)));
    p -= r * acs;
    p += ecs * clamp(-dot(p, ecs), 0.0, r * acs.y / ecs.y);
    return length(p) * sign(p.x);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    vec3 col = vec3(0.0);
    float t = TIME * speed * 0.5;
    
    for (float i = 0.0; i < 6.0; i++) {
        float id = i + 1.0;
        float angle = id * 1.23;
        vec2 center = vec2(cos(angle), sin(angle)) * mod(t * 0.2 + id * 0.5, 2.0);
        vec2 p = uv - center;
        
        float d = starSDF(p, starSize * (0.2 + 0.1 * id), 4, 3.0);
        float glow = 0.02 / (abs(d) + 0.01);
        
        vec3 starCol = hsv2rgb(vec3(fract(hueShift + id * 0.15 + t * 0.1), 0.9, 1.0));
        col += starCol * glow * glowIntensity * smoothstep(2.0, 0.0, length(center));
    }
    
    col = clamp(col, 0.0, 1.0);
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}