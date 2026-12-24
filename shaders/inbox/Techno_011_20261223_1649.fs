/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Heavy Brutalist Techno & Industrial gates with sharp laser accents.", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "scale", "TYPE": "float", "DEFAULT": 2.0, "MIN": 1.0, "MAX": 5.0 }, { "NAME": "gateWidth", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.2, "MAX": 0.9 }, { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 1.5 }, { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.0 } ] }*/
mat2 rot(float a) {
    float s = sin(a), c = cos(a);
    return mat2(c, -s, s, c);
}

vec3 hsv2rgb(vec3 c) {
    vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
    vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
    return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.xy.x, RENDERSIZE.xy.y);
    uv *= scale;
    
    float t = mod(TIME * speed * 0.785398, 6.2831853);
    float audioP = pow(clamp(audioMed, 0.0, 1.0), 2.5) * 0.3;
    
    vec2 st = abs(uv);
    float box = max(st.x, st.y);
    
    // Sliding Brutalist Gates
    float gateOffset = sin(t) * 0.2;
    float gate1 = smoothstep(gateWidth, gateWidth + 0.02, st.x + gateOffset);
    float gate2 = smoothstep(gateWidth, gateWidth + 0.02, st.y - gateOffset);
    
    // Structural Trusses & Circuit lines
    vec2 grid = abs(fract(uv * 4.0 - 0.5) - 0.5) / fwidth(uv * 4.0);
    float line = min(grid.x, grid.y);
    float truss = 1.0 - min(line, 1.0);
    
    // Center Laser Core
    float core = smoothstep(0.3 + audioP, 0.0, box);
    
    vec3 colBase = hsv2rgb(vec3(fract(0.0 + hueShift), 0.9, 1.0));
    vec3 col = vec3(0.0);
    
    col += colBase * truss * (1.0 - gate1) * 0.8;
    col += vec3(0.0, 1.0, 0.9) * gate2 * 0.7;
    col += vec3(1.0, 0.1, 0.2) * core * 1.5;
    
    col *= glowIntensity;
    
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}
