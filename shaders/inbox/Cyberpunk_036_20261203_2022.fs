/*{ "ISFVSN": "2.0", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "tunnelSize", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 }, { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 1.5 }, { "NAME": "beamWidth", "TYPE": "float", "DEFAULT": 0.1, "MIN": 0.02, "MAX": 0.3 } ] }*/

vec3 palette(float t) {
    vec3 a = vec3(0.5, 0.5, 0.5);
    vec3 b = vec3(0.5, 0.5, 0.5);
    vec3 c = vec3(1.0, 1.0, 1.0);
    vec3 d = vec3(0.0, 0.33, 0.67) + hueShift;
    return a + b * cos(6.28318 * (c * t + d));
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    vec2 p = uv * tunnelSize;
    
    float d = length(p);
    if (d < 0.05) {
        gl_FragColor = vec4(0.0);
        return;
    }
    
    float a = atan(p.y, p.x);
    float t = TIME * speed * 0.5;
    
    // Hexagon repeating pattern
    float r = fract(1.0 / d + t);
    float gate = smoothstep(beamWidth, 0.0, abs(r - 0.5) - beamWidth);
    
    // Angular modulation
    float angMod = sin(a * 6.0 + t * 2.0);
    
    vec3 col = palette(d * 0.5 + t * 0.2) * gate * (1.0 / (d * d * 2.0 + 0.1));
    col *= (0.8 + 0.2 * angMod);
    col *= glowIntensity;
    
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}