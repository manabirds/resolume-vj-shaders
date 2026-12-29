/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Nested 3D Platonic solids featuring an outer icosahedron and a counter-rotating inner octahedron project purely analytically without raymarching.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 },
    { "NAME": "uRotSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.1, "MAX": 3.0 },
    { "NAME": "uLineWidth", "TYPE": "float", "DEFAULT": 0.003, "MIN": 0.001, "MAX": 0.015 },
    { "NAME": "uVertexFlare", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
mat3 rotY(float a) { float c = cos(a), s = sin(a); return mat3(c, 0, s, 0, 1, 0, -s, 0, c); }
mat3 rotX(float a) { float c = cos(a), s = sin(a); return mat3(1, 0, 0, 0, c, -s, 0, s, c); }

float lineSeg(vec2 p, vec2 a, vec2 b) {
    vec2 pa = p - a, ba = b - a;
    float h = clamp(dot(pa, ba) / dot(ba, ba), 0.0, 1.0);
    return length(pa - ba * h);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float kick = pow(clamp(max(uAudioLow, audioBass), 0.0, 1.0), 2.5);
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;

    mat3 mOut = rotY(t * uRotSpeed) * rotX(t * uRotSpeed * 0.73);
    mat3 mIn = rotY(-t * uRotSpeed * 1.4) * rotX(-t * uRotSpeed * 0.91);

    vec3 col = vec3(0.0);
    
    // Outer Icosahedron golden-ratio vertices projection
    float phi = 1.61803398875;
    vec3 vIco[12];
    vIco[0]=vec3(-1, phi, 0); vIco[1]=vec3(1, phi, 0); vIco[2]=vec3(-1, -phi, 0); vIco[3]=vec3(1, -phi, 0);
    vIco[4]=vec3(0, -1, phi); vIco[5]=vec3(0, 1, phi); vIco[6]=vec3(0, -1, -phi); vIco[7]=vec3(0, 1, -phi);
    vIco[8]=vec3(phi, 0, -1); vIco[9]=vec3(phi, 0, 1); vIco[10]=vec3(-phi, 0, -1); vIco[11]=vec3(-phi, 0, 1);

    vec2 pIco[12];
    for (int i = 0; i < 12; i++) {
        vec3 p3 = mOut * (normalize(vIco[i]) * 0.42 * uScale);
        pIco[i] = p3.xy / (1.0 - p3.z * 0.4);
        // Vertex flares
        float dV = length(uv - pIco[i]);
        float flare = (exp(-dV * 60.0) + 0.002 / (dV + 0.002)) * (0.8 + kick * 2.0) * uVertexFlare;
        col += vec3(0.2, 0.7, 1.0) * flare * (p3.z + 0.6);
    }

    // Selectively render icosahedron edge loop
    for (int i = 0; i < 12; i++) {
        for (int j = i + 1; j < 12; j++) {
            if (length(vIco[i] - vIco[j]) < 2.05) {
                float d = lineSeg(uv, pIco[i], pIco[j]);
                float beam = uLineWidth / max(d, 0.0005);
                col += vec3(0.1, 0.5, 0.9) * beam * 0.35;
            }
        }
    }

    // Inner Octahedron vertices projection
    vec3 vOct[6];
    vOct[0]=vec3(1,0,0); vOct[1]=vec3(-1,0,0); vOct[2]=vec3(0,1,0);
    vOct[3]=vec3(0,-1,0); vOct[4]=vec3(0,0,1); vOct[5]=vec3(0,0,-1);
    vec2 pOct[6];
    for (int i = 0; i < 6; i++) {
        vec3 p3 = mIn * (vOct[i] * 0.22 * uScale * (1.0 + kick * 0.25));
        pOct[i] = p3.xy / (1.0 - p3.z * 0.4);
        float dV = length(uv - pOct[i]);
        col += vec3(1.0, 0.3, 0.8) * exp(-dV * 80.0) * (1.2 + kick * 2.0);
    }
    for (int i = 0; i < 6; i++) {
        for (int j = i + 1; j < 6; j++) {
            if (length(vOct[i] - vOct[j]) < 1.45) {
                float d = lineSeg(uv, pOct[i], pOct[j]);
                float beam = uLineWidth / max(d, 0.0004);
                col += vec3(1.0, 0.2, 0.6) * beam * 0.55;
            }
        }
    }

    // Outer thin circular orbit guide
    float ringD = abs(length(uv) - 0.43 * uScale);
    col += vec3(0.0, 0.6, 0.8) * (0.001 / (ringD + 0.001)) * 0.4;

    col *= uGlow;
    col = (1.0 - exp(-col * 1.3));
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);

    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
