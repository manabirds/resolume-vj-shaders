/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Sharp neon geometric wireframe matrix with high contrast and pure black ground.", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "scale", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 10.0 }, { "NAME": "rotationSpeed", "TYPE": "float", "DEFAULT": 0.5, "MIN": -2.0, "MAX": 2.0 }, { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.2, "MAX": 1.5 }, { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 1.0 } ] }*/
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
    float t = mod(TIME * speed * 0.5, 6.2831853);
    uv = rot(t * rotationSpeed) * uv;
    uv *= scale;
    
    vec2 g = abs(fract(uv) - 0.5);
    float line = min(g.x, g.y);
    float wire = smoothstep(0.08, 0.02, line);
    
    float diag = abs(uv.x + uv.y);
    float dLine = smoothstep(0.05, 0.01, abs(fract(diag) - 0.5));
    
    vec3 colBase = hsv2rgb(vec3(fract(length(uv) * 0.1 + hueShift), 0.9, 1.0));
    vec3 col = colBase * wire * 1.2 + vec3(0.0, 1.0, 0.8) * dLine * 0.8;
    
    col *= glowIntensity;
    
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}
