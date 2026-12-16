/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Mainstage EDM Festival Neon Hex Tunnel Layer 4 Main Visual Loop",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uGateCount", "TYPE": "float", "DEFAULT": 6.0, "MIN": 3.0, "MAX": 12.0 },
    { "NAME": "uGlowBloom", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "uHueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uPrimaryColor", "TYPE": "color", "DEFAULT": [0.0, 0.95, 1.0, 1.0] },
    { "NAME": "uSecondaryColor", "TYPE": "color", "DEFAULT": [1.0, 0.05, 0.6, 1.0] }
  ]
}*/
float sdHexagon(vec2 p, float r) {
    const vec3 k = vec3(-0.866025404, 0.5, 0.577350269);
    p = abs(p);
    p -= 2.0 * min(dot(k.xy, p), 0.0) * k.xy;
    p -= vec2(clamp(p.x, -k.z * r, k.z * r), r);
    return length(p) * sign(p.y);
}

vec3 hueRotate(vec3 col, float a) {
    vec3 k = vec3(0.57735);
    float c = cos(a * 6.2831853);
    return col * c + cross(k, col) * sin(a * 6.2831853) + k * dot(k, col) * (1.0 - c);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    float bassPulse = pow(clamp(audioBass, 0.0, 1.0), 2.5) * 0.4;

    vec3 accCol = vec3(0.0);
    float count = uGateCount;

    for(int i = 0; i < 12; i++) {
        if(float(i) >= count) break;
        float fi = float(i);
        float travel = mod(fi / count - (TIME * uSpeed * 0.4), 1.0);
        float z = 0.04 + travel * 1.5;
        vec2 projUV = uv / z;

        float rotAngle = sin(t + fi * 0.5) * 0.15;
        float cosR = cos(rotAngle);
        float sinR = sin(rotAngle);
        vec2 rotUV = vec2(projUV.x * cosR - projUV.y * sinR, projUV.x * sinR + projUV.y * cosR);

        float hexD = abs(sdHexagon(rotUV, 0.5 + bassPulse));
        float lineGlow = (0.012 * z) / (hexD + 0.008);

        vec3 gateCol = mix(uPrimaryColor.rgb, uSecondaryColor.rgb, mod(fi, 2.0));
        accCol += gateCol * lineGlow * smoothstep(1.5, 0.2, z);
    }

    float laserY = abs(uv.y) - 0.01;
    float laserFan = (0.004) / (abs(laserY) + 0.005) * smoothstep(0.0, 0.4, abs(uv.x));
    accCol += uPrimaryColor.rgb * laserFan * 0.5;

    accCol *= uGlowBloom * (1.0 + audioVolume * 0.5);
    accCol = hueRotate(accCol, uHueShift);

    gl_FragColor = vec4(accCol, 1.0);
}
