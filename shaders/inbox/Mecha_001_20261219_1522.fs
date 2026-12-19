/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "gearScale", "TYPE": "float", "DEFAULT": 4.0, "MIN": 2.0, "MAX": 8.0 }, { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 1.5 }, { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [0.0, 0.8, 1.0, 1.0] } ] }*/
mat3 rotZ(float a) {
    float c = cos(a), s = sin(a);
    return mat3(c, -s, 0.0, s, c, 0.0, 0.0, 0.0, 1.0);
}

vec3 palette(float t, vec3 c) {
    vec3 a = vec3(0.5, 0.5, 0.5);
    vec3 b = vec3(0.5, 0.5, 0.5);
    vec3 d = vec3(0.0, 0.33, 0.67) + hueShift;
    return a + b * cos(6.28318 * (d + t * c));
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * speed, 8.0) * 0.78539816;
    vec2 tc = vec2(cos(t), sin(t));
    
    float r = length(uv);
    float a = atan(uv.y, uv.x);
    
    float gear1 = sin(a * gearScale + t * 4.0);
    float gear2 = cos(a * (gearScale * 1.5) - t * 6.0);
    
    float core = smoothstep(0.35, 0.1, r) * (0.8 + 0.2 * audioBass);
    float ring1 = smoothstep(0.02, 0.0, abs(r - 0.4 + gear1 * 0.05));
    float ring2 = smoothstep(0.02, 0.0, abs(r - 0.6 + gear2 * 0.03));
    
    vec3 col = vec3(0.0);
    vec3 baseCol = primaryColor.rgb;
    
    col += baseCol * core * 2.0;
    col += palette(r + t * 0.1, vec3(1.0)) * ring1 * glowIntensity;
    col += palette(r * 2.0 - t * 0.2, vec3(1.0)) * ring2 * glowIntensity * 1.5;
    
    float rays = sin(a * 12.0 + t * 2.0) * 0.5 + 0.5;
    col += baseCol * rays * smoothstep(0.7, 0.2, r) * 0.3;
    
    col = col / (col + vec3(1.0));
    gl_FragColor = vec4(col, 1.0);
}
