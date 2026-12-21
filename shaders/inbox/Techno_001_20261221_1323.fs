/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Brutalist Heavy Metal Industrial Gate Structures",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uGateOpen", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uSpecular", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.2, "MAX": 2.5 },
    { "NAME": "uAudioBass", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
#define TWO_PI 6.28318530718

float boxSDF(vec2 p, vec2 b) {
    vec2 d = abs(p) - b;
    return length(max(d, 0.0)) + min(max(d.x, d.y), 0.0);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float loopT = mod(TIME * uSpeed, 8.0) / 8.0 * TWO_PI;
    float bassBoost = pow(clamp(uAudioBass, 0.0, 1.0), 2.5) + audioBass * 0.6;

    // Sliding gate displacement
    float slide = (sin(loopT) * 0.5 + 0.5) * (0.15 + uGateOpen * 0.35) * (1.0 + bassBoost * 0.3);

    // 2.5D Height-field normal lighting
    vec2 gateUV = uv;
    float signX = sign(gateUV.x);
    gateUV.x = abs(gateUV.x) - slide;

    float d1 = boxSDF(gateUV - vec2(0.3, 0.0), vec2(0.18, 0.45));
    float d2 = boxSDF(gateUV - vec2(0.42, 0.2), vec2(0.06, 0.15));
    float d3 = boxSDF(gateUV - vec2(0.42, -0.2), vec2(0.06, 0.15));
    float d = min(d1, min(d2, d3));

    // Wireframe truss lines
    float truss = abs(fract(uv.y * 8.0 + uv.x * signX * 4.0) - 0.5);
    float trussLine = smoothstep(0.08, 0.02, truss) * smoothstep(0.48, 0.25, abs(uv.x));

    // Orbiting 3D light
    vec3 lightPos = vec3(cos(loopT) * 0.6, sin(loopT * 1.5) * 0.4, 0.5);
    vec3 normal = vec3(0.0, 0.0, 1.0);
    normal.x = -dFdx(d) * 12.0;
    normal.y = -dFdy(d) * 12.0;
    normal = normalize(normal);

    vec3 p3 = vec3(uv, 0.0);
    vec3 lDir = normalize(lightPos - p3);
    vec3 vDir = vec3(0.0, 0.0, 1.0);
    vec3 hDir = normalize(lDir + vDir);

    float diff = max(dot(normal, lDir), 0.0);
    float spec = pow(max(dot(normal, hDir), 0.0), 24.0) * uSpecular;
    float edge = smoothstep(0.02, 0.0, abs(d));

    vec3 metalCol = vec3(0.15, 0.18, 0.22) * diff + vec3(0.85, 0.95, 1.0) * spec;
    vec3 laserEdge = vec3(1.0, 0.1, 0.2) * edge * (1.8 + bassBoost * 2.0);
    vec3 trussCol = vec3(0.0, 0.7, 0.9) * trussLine * 0.5;

    float inGate = smoothstep(0.005, 0.0, d);
    vec3 col = inGate * metalCol + laserEdge + trussCol;

    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
