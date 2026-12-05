/*{ "ISFVSN": "2.0", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "scale", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.5, "MAX": 3.0 }, { "NAME": "density", "TYPE": "float", "DEFAULT": 5.0, "MIN": 1.0, "MAX": 10.0 }, { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 1.5 }, { "NAME": "pulse", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "twist", "TYPE": "float", "DEFAULT": 0.2, "MIN": -1.0, "MAX": 1.0 } ] }*/

vec3 palette(float t) {
    vec3 a = vec3(0.5, 0.5, 0.5);
    vec3 b = vec3(0.5, 0.5, 0.5);
    vec3 c = vec3(1.0, 1.0, 1.0);
    vec3 d = vec3(0.0, 0.33, 0.67) + hueShift;
    return a + b * cos(6.28318 * (c * t + d));
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    
    float t = TIME * speed;
    float r = length(uv);
    float a = atan(uv.y, uv.x) + t * twist;
    
    // Safe center, volumetric tunnel effect
    vec2 p = uv * scale;
    float angle = atan(p.y, p.x);
    float dist = length(p);
    
    float z = 1.0 / (dist + 0.05) + t * 2.0;
    float idx = floor(z * density);
    
    vec2 st = vec2(angle / 3.14159, fract(z * density) - 0.5);
    
    float d_geom = abs(st.x) - (0.3 + 0.1 * sin(t + idx));
    float glow = 0.02 / (abs(d_geom) + 0.02);
    
    glow *= smoothstep(0.0, 0.2, dist);
    glow *= (1.0 + pulse * sin(t * 4.0 + idx));
    
    vec3 col = palette(idx * 0.1 + hueShift) * glow * glowIntensity;
    
    // Screen / Add friendly black background
    col *= smoothstep(0.0, 0.1, dist);
    
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}