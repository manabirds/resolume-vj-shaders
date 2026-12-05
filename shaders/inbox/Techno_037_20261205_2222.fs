/*{ "ISFVSN": "2.0", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "scale", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.5, "MAX": 3.0 }, { "NAME": "density", "TYPE": "float", "DEFAULT": 2.0, "MIN": 0.5, "MAX": 4.0 }, { "NAME": "glow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "pulse", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "twist", "TYPE": "float", "DEFAULT": 0.5, "MIN": -2.0, "MAX": 2.0 } ] }*/

void main() {
    vec2 p = (gl_FragCoord.xy * 2.0 - RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = TIME * speed;
    
    if (length(p) < 0.2) {
        gl_FragColor = vec4(0.0, 0.0, 0.0, 1.0);
        return;
    }
    
    vec3 col = vec3(0.0);
    vec2 uv = p * scale;
    float d = 10.0;
    
    for(int i=0; i<4; i++) {
        uv = abs(uv) / clamp(dot(uv, uv), 0.2, 1.0) - density;
        d = min(d, length(uv));
    }
    
    float pattern = sin(d * 5.0 + t) * 0.5 + 0.5;
    vec3 baseCol = vec3(0.1, 0.2, 0.3) + 0.3 * sin(hueShift * 6.28 + vec3(0.0, 2.0, 4.0));
    col = baseCol * pattern * glow * (1.0 + pulse * sin(t * 3.0));
    col += vec3(0.8, 0.1, 0.2) * smoothstep(0.4, 0.0, abs(p.x)) * 0.8;
    
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}