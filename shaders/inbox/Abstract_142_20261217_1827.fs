/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Dynamic multi-colored neon plasma vortex",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "scale", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "twist", "TYPE": "float", "DEFAULT": 2.2, "MIN": 0.5, "MAX": 5.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [0.0, 0.9, 1.0, 1.0] },
    { "NAME": "secondaryColor", "TYPE": "color", "DEFAULT": [1.0, 0.1, 0.6, 1.0] }
  ]
}*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * speed, 8.0) * (6.2831853 / 8.0);
    vec2 tCirc = vec2(cos(t), sin(t));
    
    float r = length(uv);
    float theta = atan(uv.y, uv.x) + r * twist + tCirc.x * 0.5;
    vec2 p = vec2(cos(theta), sin(theta)) * r * scale;
    
    float n = 0.0;
    float amp = 1.0;
    for (int i = 0; i < 4; i++) {
        p += vec2(sin(p.y * 1.5 + tCirc.y), cos(p.x * 1.5 - tCirc.x));
        n += amp * abs(sin(p.x + p.y));
        amp *= 0.5;
        p *= 1.6;
    }
    
    float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * audioBass;
    n = pow(n * 0.6, 1.8) * (1.0 + beat * 0.4);
    
    vec3 col = mix(primaryColor.rgb, secondaryColor.rgb, 0.5 + 0.5 * sin(n * 4.0 + t));
    col += vec3(0.2, 0.5, 1.0) * (sin(r * 8.0 - t * 2.0) * 0.5 + 0.5);
    col *= n * glowIntensity * 1.8;
    col = col / (col + vec3(0.8));
    
    float angle = hueShift * 6.28318;
    col = cos(angle) * col + sin(angle) * cross(vec3(0.577), col) + (1.0 - cos(angle)) * dot(vec3(0.577), col) * vec3(0.577);
    
    gl_FragColor = vec4(col, 1.0);
}
