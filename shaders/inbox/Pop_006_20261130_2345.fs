/*{ "ISFVSN": "2.0", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "starCount", "TYPE": "float", "DEFAULT": 12.0, "MIN": 4.0, "MAX": 30.0 }, { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.1, "MAX": 1.5 }, { "NAME": "zoom", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.5, "MAX": 4.0 } ] }*/

vec3 hsv2rgb(vec3 c) {
    vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
    vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
    return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

float starSDF(vec2 p, float pts, float r1, float r2) {
    float an = 3.14159265 / pts;
    float en = 3.14159265 / pts;
    vec2 acs = vec2(cos(an), sin(an));
    vec2 ecs = vec2(cos(en), sin(en));
    float bn = mod(atan(p.x, p.y), 2.0 * an) - an;
    p = length(p) * vec2(cos(bn), abs(sin(bn)));
    p -= r1 * acs;
    p += ecs * clamp(dot(p, ecs), 0.0, r2 * acs.x / ecs.x);
    return length(p) * sign(p.x);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv *= zoom;
    
    float t = TIME * speed * 0.5;
    vec3 col = vec3(0.0);
    
    for(float i = 0.0; i < 15.0; i++) {
        float fi = i + 1.0;
        if(fi > starCount) break;
        
        float phase = t * (0.2 + 0.05 * fi) + fi * 1.5;
        float scale = mod(phase, 3.0);
        float alpha = smoothstep(0.0, 0.5, scale) * smoothstep(3.0, 2.0, scale);
        
        vec2 center = vec2(
            sin(fi * 123.45) * 0.6,
            cos(fi * 678.90) * 0.6
        );
        
        vec2 p = uv - center;
        float rot = t * (mod(fi, 2.0) == 0.0 ? 1.0 : -1.0) * 0.5;
        mat2 rotMat = mat2(cos(rot), -sin(rot), sin(rot), cos(rot));
        p = rotMat * p;
        
        float d = abs(starSDF(p, 4.0, 0.1 * scale, 0.3 * scale));
        float glow = 0.02 / (d + 0.01);
        
        float h = fract(hueShift + fi * 0.07 + t * 0.1);
        vec3 starCol = hsv2rgb(vec3(h, 0.8, 1.0));
        
        col += starCol * glow * alpha * glowIntensity;
    }
    
    col = clamp(col, 0.0, 1.0);
    gl_FragColor = vec4(col, 1.0);
}