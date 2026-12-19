/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] High-speed EDM Festival Hexagon Neon Laser Gates",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "laserFans", "TYPE": "float", "DEFAULT": 6.0, "MIN": 3.0, "MAX": 12.0 },
    { "NAME": "gateDensity", "TYPE": "float", "DEFAULT": 8.0, "MIN": 4.0, "MAX": 16.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.4, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float sdHexagon(vec2 p, float r) {
    const vec3 k = vec3(-0.866025404, 0.5, 0.577350269);
    p = abs(p);
    p -= 2.0 * min(dot(k.xy, p), 0.0) * k.xy;
    p -= vec2(clamp(p.x, -k.z * r, k.z * r), r);
    return length(p) * sign(p.y);
}

vec3 rotateHue(vec3 col, float shift) {
    vec3 k = vec3(0.57735);
    float c = cos(shift * 6.2831853);
    float s = sin(shift * 6.2831853);
    return col * c + cross(k, col) * s + k * dot(k, col) * (1.0 - c);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float loopProgress = mod(TIME * speed, 8.0) / 8.0;
    float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + audioBass * 0.7);

    vec3 col = vec3(0.0);

    for (int i = 0; i < 10; i++) {
        float fi = float(i);
        float zProgress = fract(fi / 10.0 - loopProgress);
        float z = mix(0.05, 3.5, zProgress);
        float scale = 1.0 / z;
        vec2 p = uv * scale;
        
        float rotA = sin(loopProgress * 6.2831853) * 0.2 + fi * 0.1;
        mat2 rot = mat2(cos(rotA), -sin(rotA), sin(rotA), cos(rotA));
        p = rot * p;

        float d = abs(sdHexagon(p, 0.8));
        float beam = (0.015 * scale) / (d + 0.008);
        beam *= smoothstep(0.0, 0.2, zProgress) * smoothstep(1.0, 0.8, zProgress);

        vec3 gateCol = mix(vec3(0.0, 1.0, 0.9), vec3(1.0, 0.0, 0.6), fract(fi * 0.3));
        col += gateCol * beam;
    }

    float theta = atan(uv.y, abs(uv.x));
    float fan = sin(theta * laserFans + loopProgress * 6.2831853 * 2.0);
    fan = pow(max(fan, 0.0), 12.0) * (0.015 / (length(uv) + 0.02));
    col += vec3(1.0, 0.2, 0.4) * fan * (1.0 + audioHigh * 2.0);

    col = (col / (col + vec3(1.0))) * glowIntensity * (1.0 + beat);
    col = rotateHue(col, hueShift);

    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}
