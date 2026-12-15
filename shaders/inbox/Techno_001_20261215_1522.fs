/*{ "ISFVSN": "2.0", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "metalness", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "gridDensity", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 12.0 }, { "NAME": "laserColor", "TYPE": "color", "DEFAULT": [1.0, 0.1, 0.3, 1.0] } ] }*/
void main() {
    vec2 p = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * speed, 8.0) * 0.785398;
    
    vec2 gp = abs(p * gridDensity);
    float grid = max(gp.x, gp.y);
    float frame = abs(max(gp.x, gp.y) - (2.0 + sin(t) * 0.2));
    
    float edge = smoothstep(0.1, 0.0, abs(grid - 1.5));
    float core = smoothstep(0.05, 0.0, frame);
    
    vec3 normal = normalize(vec3(p, 0.5 + 0.5 * cos(t)));
    vec3 lightDir = normalize(vec3(cos(t), sin(t), 1.0));
    float diff = max(dot(normal, lightDir), 0.0);
    
    vec3 col = vec3(0.15, 0.18, 0.22) * (diff + 0.2) * metalness;
    col += laserColor.rgb * (edge + core * 2.0);
    
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}
