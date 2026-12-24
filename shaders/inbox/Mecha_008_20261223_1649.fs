/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Futuristic mecha targeting HUD grid with sweeping radar and high contrast.", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "scale", "TYPE": "float", "DEFAULT": 2.0, "MIN": 0.5, "MAX": 5.0 }, { "NAME": "hudRings", "TYPE": "float", "DEFAULT": 4.0, "MIN": 2.0, "MAX": 8.0 }, { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 1.5 }, { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 1.0 } ] }*/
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
    float r = length(uv);
    float a = atan(uv.y, uv.x);
    
    // Concentric HUD rings
    float rings = abs(sin(r * hudRings * 3.14159 - t));
    rings = smoothstep(0.15, 0.02, rings);
    
    // Radar Sweep
    float sweepAngle = mod(a - t, 6.2831853);
    float sweep = smoothstep(0.0, 0.5, sweepAngle) * smoothstep(1.5, 0.5, sweepAngle);
    
    vec3 colBase = hsv2rgb(vec3(fract(0.3 + hueShift), 0.9, 1.0));
    vec3 col = vec3(0.0);
    
    col += colBase * rings * 1.5;
    col += vec3(0.0, 1.0, 0.4) * sweep * step(r, 1.2) * 1.2;
    
    col *= glowIntensity;
    
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}
