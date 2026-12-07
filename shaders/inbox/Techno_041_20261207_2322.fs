/*{ "ISFVSN": "2.0", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "density", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.5, "MAX": 4.0 }, { "NAME": "glow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 1.5 }, { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [0.0, 0.9, 1.0, 1.0] }, { "NAME": "accentColor", "TYPE": "color", "DEFAULT": [1.0, 0.1, 0.2, 1.0] } ] }*/

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    vec3 col = vec3(0.0);
    float t = TIME * speed * 0.5 + phase * 6.2831853;
    
    if (length(uv) > 0.15) {
        vec2 p = uv * density;
        p *= mat2(cos(t*0.2), -sin(t*0.2), sin(t*0.2), cos(t*0.2));
        
        vec2 grid = abs(fract(p - 0.5) - 0.5) / fwidth(p);
        float line = min(grid.x, grid.y);
        float pattern = 1.0 - min(line, 1.0);
        
        float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0);
        float audioBoost = 1.0 + audioBass * 0.8;
        
        vec3 base = primaryColor.rgb * pattern;
        vec3 acc = accentColor.rgb * (1.0 - smoothstep(0.0, 0.3, length(uv)));
        
        col = (base * 1.5 + acc * (2.0 + beat * 2.0)) * glow * audioBoost;
    }
    
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}