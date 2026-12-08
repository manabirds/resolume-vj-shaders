/*{ "ISFVSN": "2.0", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "density", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.5, "MAX": 3.0 }, { "NAME": "scaleVal", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 }, { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 1.5 }, { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [0.0, 0.9, 1.0, 1.0] } ] }*/

mat2 rot(float a) {
    float c = cos(a), s = sin(a);
    return mat2(c, -s, s, c);
}

float box(vec2 p, vec2 b) {
    vec2 d = abs(p) - b;
    return length(max(d, 0.0)) + min(max(d.x, d.y), 0.0);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv *= scaleVal;
    
    if (length(uv) < 0.2) {
        gl_FragColor = vec4(0.0);
        return;
    }

    float t = TIME * speed * 0.5;
    vec2 p = uv;
    p *= rot(t * 0.2);
    
    float d = 10.0;
    for (int i = 0; i < 4; i++) {
        p = abs(p) - (0.4 / density);
        p *= rot(0.7);
        d = min(d, box(p, vec2(0.15, 0.02)));
    }

    float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0);
    float audioBoost = 1.0 + audioBass * 0.8;

    float edge = smoothstep(0.01, 0.0, abs(d) - 0.005);
    
    vec3 col = primaryColor.rgb * edge * glowIntensity * audioBoost;
    col += vec3(1.0, 0.2, 0.4) * smoothstep(0.05, 0.0, abs(length(uv) - (0.5 + beat * 0.1)));
    
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}