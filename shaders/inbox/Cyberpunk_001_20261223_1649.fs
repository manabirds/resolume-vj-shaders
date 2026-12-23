/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Layer 4 Mainstage EDM Perspective Neon Gate Tunnel",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "gateScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "glowWidth", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "pulseKick", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 1.5 }
  ]
}*/
#define TWO_PI 6.28318530718

float sdHexagon(in vec2 p, in float r) {
    const vec3 k = vec3(-0.866025404, 0.5, 0.577350269);
    p = abs(p);
    p -= 2.0 * min(dot(k.xy, p), 0.0) * k.xy;
    p -= vec2(clamp(p.x, -k.z * r, k.z * r), r);
    return length(p) * sign(p.y);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * speed, 8.0) * TWO_PI / 8.0;
    float bassImpact = pow(clamp(audioBass, 0.0, 1.0), 2.5) * pulseKick;

    vec3 col = vec3(0.0);

    // 8 tunnel slices seamlessly wrapped in depth
    for (int i = 0; i < 8; i++) {
        float fi = float(i);
        float zNorm = fract((fi / 8.0) - (TIME * speed * 0.35));
        float z = mix(4.0, 0.2, zNorm);

        vec2 p = uv * z / gateScale;
        // Twist slightly with depth and time
        float ang = sin(t + z * 0.8) * 0.3;
        mat2 m = mat2(cos(ang), -sin(ang), sin(ang), cos(ang));
        p = m * p;

        float d = abs(sdHexagon(p, 0.75 + bassImpact * 0.15)) - 0.015;
        float lineIntensity = (0.008 * glowWidth) / (abs(d) + 0.005);
        
        // Depth fog / fade
        float fade = smoothstep(4.0, 2.5, z) * smoothstep(0.15, 0.45, z);
        
        vec3 neonColor = mix(vec3(0.0, 1.0, 0.9), vec3(1.0, 0.05, 0.6), fract(fi * 0.25 + hueShift));
        col += neonColor * lineIntensity * fade;
    }

    // Central speed particle streaks
    float r = length(uv);
    float theta = atan(uv.y, uv.x);
    float rays = pow(sin(theta * 12.0 + t * 4.0) * 0.5 + 0.5, 8.0);
    col += vec3(0.3, 0.8, 1.0) * rays * exp(-r * 3.0) * 0.8;

    // Reflective floor simulation along bottom
    if (uv.y < -0.3) {
        col += col * 0.4 * abs(uv.y + 0.3);
    }

    col = col / (1.0 + col * 0.35);
    gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
