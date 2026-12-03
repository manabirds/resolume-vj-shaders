/*{ "ISFVSN": "2.0", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "starCount", "TYPE": "float", "DEFAULT": 8.0, "MIN": 3.0, "MAX": 20.0 }, { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.1, "MAX": 1.5 }, { "NAME": "zoom", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 } ] }*/

vec3 palette(float t) {
    vec3 a = vec3(0.5, 0.5, 0.5);
    vec3 b = vec3(0.5, 0.5, 0.5);
    vec3 c = vec3(1.0, 1.0, 1.0);
    vec3 d = vec3(0.0, 0.33, 0.67) + hueShift;
    return a + b * cos(6.28318 * (c * t + d));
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
    uv *= zoom;
    
    vec3 col = vec3(0.0);
    float t = TIME * speed * 0.5;
    
    for(float i = 0.0; i < 12.0; i++) {
        if(i >= starCount) break;
        float fi = i + 1.0;
        float phase = fract(t * 0.2 + fi * 0.1);
        float scale = mix(0.1, 2.5, phase);
        float alphaFade = sin(phase * 3.14159) * glowIntensity;
        
        vec2 pos = uv;
        float rot = t * (mod(i, 2.0) == 0.0 ? 0.5 : -0.5);
        mat2 rotMat = mat2(cos(rot), -sin(rot), sin(rot), cos(rot));
        pos *= rotMat;
        
        float d = starSDF(pos, 0.3 * scale, 4, 2.0);
        vec3 colAdd = palette(fi * 0.1 + t * 0.1);
        
        float intensity = 0.01 / (abs(d) + 0.01);
        col += colAdd * intensity * alphaFade;
    }
    
    col = clamp(col, 0.0, 1.0);
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}