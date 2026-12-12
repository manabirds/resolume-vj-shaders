/*{ "ISFVSN": "2.0", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "tunnelDensity", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 8.0 }, { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.5, "MAX": 1.5 }, { "NAME": "scale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 }, { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [0.0, 0.9, 1.0, 1.0] } ] }*/
vec3 hsv2rgb(vec3 c) {
    vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
    vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
    return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv *= scale;
    float t = mod(TIME * speed, 8.0) * (6.2831853 / 8.0);
    float beat = 0.5 + 0.5 * cos(phase * 6.2831853);
    float bass = audioBass * 0.8;

    float r = length(uv);
    float a = atan(uv.y, uv.x);

    float z = 1.0 / (r + 0.1);
    z += t * 2.0;
    float dz = fract(z * 0.2 * tunnelDensity);

    vec3 col = vec3(0.0);
    float gate = smoothstep(0.4, 0.45, abs(dz - 0.5));
    
    vec3 neonCyan = primaryColor.rgb;
    vec3 neonPink = hsv2rgb(vec3(fract(0.83 + hueShift), 0.9, 1.0));
    vec3 laserCol = mix(neonCyan, neonPink, sin(a * 4.0 + t) * 0.5 + 0.5);

    float ray = (1.0 - gate) * (1.0 / (r + 0.2)) * (0.8 + bass);
    col += laserCol * ray * glowIntensity;

    float gridLines = sin(a * 8.0) * sin(z * 10.0);
    col += vec3(0.1, 0.5, 1.0) * smoothstep(0.9, 0.95, abs(gridLines)) * (1.0 - r) * 0.5;

    col *= smoothstep(1.5, 0.2, r);
    
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}
