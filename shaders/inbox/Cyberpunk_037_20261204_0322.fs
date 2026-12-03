/*{ "ISFVSN": "2.0", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.1, "MAX": 1.5 }, { "NAME": "gateDensity", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 6.0 }, { "NAME": "beatPulse", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 } ] }*/

vec3 palette(float t, vec3 a, vec3 b, vec3 c, vec3 d) {
    return a + b * cos(6.28318 * (c * t + d));
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    
    vec2 p = uv;
    float r = length(p);
    float a = atan(p.y, p.x);
    
    float t = TIME * speed;
    
    // Tunnel effect
    float z = fract(t * 0.5 - r * gateDensity);
    float d = abs(r - mod(t * 0.5, 1.0));
    
    // Neon coloring
    vec3 col = vec3(0.0);
    
    // Hexagon approximation using polar coordinates
    float hex = cos(a * 3.0);
    float shape = smoothstep(0.02, 0.0, abs(r - (0.2 + 0.1 * sin(t + z * 6.28))));
    
    vec3 baseColor = palette(hueShift + z + t * 0.1, vec3(0.5), vec3(0.5), vec3(1.0), vec3(0.0, 0.33, 0.67));
    
    col += baseColor * shape * (1.0 - z) * glowIntensity;
    col += vec3(0.1, 0.5, 1.0) * (1.0 / (r * 5.0 + 0.1)) * 0.2 * glowIntensity;
    
    // Beat pulse
    col *= (1.0 + beatPulse * sin(TIME * 10.0) * 0.2);
    
    // Output
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}