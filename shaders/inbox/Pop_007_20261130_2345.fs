/*{ "ISFVSN": "2.0", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "starDensity", "TYPE": "float", "DEFAULT": 5.0, "MIN": 1.0, "MAX": 10.0 }, { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "burstRate", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 } ] }*/

vec3 hsv2rgb(vec3 c) {
    vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
    vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
    return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

float starSDF(vec2 p, float points, float innerRadius) {
    float a = atan(p.y, p.x);
    float dt = 6.2831853 / points;
    float d = 0.0;
    float r = length(p);
    float f = cos(mod(a, dt) - dt*0.5) * r;
    return f - innerRadius;
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = TIME * speed * 0.5;
    
    vec3 col = vec3(0.0);
    float alpha = 0.0;
    
    for(float i = 0.0; i < 6.0; i++) {
        float id = i + 1.0;
        float angle = id * 1.5707 + t * 0.2;
        vec2 center = vec2(cos(angle), sin(angle)) * 0.3 * sin(t * 0.5 + id);
        vec2 p = uv - center;
        
        float phase = fract(t * burstRate * 0.2 + id * 0.16);
        float scale = mix(0.1, 1.2, phase);
        float fade = sin(phase * 3.1415);
        
        vec2 sp = p / scale;
        float d = abs(starSDF(sp, 4.0, 0.15 * scale));
        
        float glow = 0.01 / (d + 0.02);
        glow *= fade * glowIntensity;
        
        float hue = fract(hueShift + id * 0.15 + t * 0.05);
        vec3 starCol = hsv2rgb(vec3(hue, 0.8, 1.0));
        
        col += starCol * glow;
        alpha += glow;
    }
    
    alpha = clamp(alpha, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}