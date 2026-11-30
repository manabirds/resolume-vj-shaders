/*{ "ISFVSN": "2.0", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "gridScale", "TYPE": "float", "DEFAULT": 5.0, "MIN": 1.0, "MAX": 15.0 }, { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.1, "MAX": 1.5 }, { "NAME": "scanSpeed", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.0, "MAX": 5.0 } ] }*/

vec3 palette(float t) {
    vec3 a = vec3(0.5, 0.5, 0.5);
    vec3 b = vec3(0.5, 0.5, 0.5);
    vec3 c = vec3(1.0, 1.0, 1.0);
    vec3 d = vec3(0.0, 0.33, 0.67) + hueShift;
    return a + b * cos(6.28318 * (c * t + d));
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    vec3 col = vec3(0.0);
    float t = TIME * speed;
    
    // Perspective grid
    vec2 p = uv;
    float horizon = -0.2;
    if (p.y < horizon) {
        float dz = 1.0 / (horizon - p.y);
        vec2 gp = vec2(p.x * dz * gridScale, dz * gridScale + t * scanSpeed);
        vec2 gv = fract(gp) - 0.5;
        float grid = smoothstep(0.4, 0.45, abs(gv.x)) * smoothstep(0.4, 0.45, abs(gv.y));
        float fade = clamp(dz * 0.1, 0.0, 1.0);
        vec3 gridCol = palette(dz * 0.05 + hueShift);
        col += gridCol * (1.0 - grid) * fade * glowIntensity;
    }
    
    // Hologram rings
    vec2 center = vec2(0.0, 0.1);
    float dist = length(uv - center);
    float ring = sin(dist * 30.0 - t * 4.0);
    float ringMask = smoothstep(0.3, 0.0, abs(dist - 0.3));
    col += palette(dist + hueShift) * abs(ring) * ringMask * glowIntensity * 1.5;
    
    // Vignette & Final Clamp
    col *= 1.0 - dot(uv, uv) * 0.5;
    float alpha = dot(col, vec3(0.299, 0.587, 0.114));
    gl_FragColor = vec4(col, alpha);
}